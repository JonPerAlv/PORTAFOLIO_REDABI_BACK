using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public static class JcfBulkLoader
    {
        private static readonly string[] HojasJovenes = { "Aprendiz JCF", "Aprendices", "Jovenes" };
        private static readonly string[] HojasTutores = { "Tutores JCF", "Tutores" };
        private static readonly string[] HojasPlanes  = { "Planes actividades", "Planes", "Planes de actividades" };

        public static async Task<int> CargarAsync(Stream stream, string tipo, int? iCveEstado)
        {
            using var wb = new XLWorkbook(stream);

            DataTable dt = tipo switch
            {
                "jovenes" => LeerJovenes(wb, iCveEstado),
                "tutores" => LeerTutores(wb, iCveEstado),
                "planes"  => LeerPlanes(wb, iCveEstado),
                _         => throw new Exception($"Tipo de archivo desconocido: {tipo}")
            };

            if (dt.Rows.Count == 0)
                return 0;

            var connStr = ConnectionUtils.GetConnStr();
            using var conn = new SqlConnection(connStr);
            await conn.OpenAsync();

            if (tipo == "planes" && iCveEstado.HasValue)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM jcf.staging_plan WHERE iCveEstado = @est";
                cmd.Parameters.AddWithValue("@est", iCveEstado.Value);
                await cmd.ExecuteNonQueryAsync();
            }
            else if (tipo == "jovenes")
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "TRUNCATE TABLE jcf.staging_aprendiz";
                await cmd.ExecuteNonQueryAsync();
            }
            else if (tipo == "tutores")
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "TRUNCATE TABLE jcf.staging_tutor";
                await cmd.ExecuteNonQueryAsync();
            }

            var tableName = tipo switch
            {
                "jovenes" => "jcf.staging_aprendiz",
                "tutores" => "jcf.staging_tutor",
                "planes"  => "jcf.staging_plan",
                _         => throw new Exception("Tipo inválido")
            };

            using var bulk = new SqlBulkCopy(conn)
            {
                DestinationTableName = tableName,
                BatchSize = 1000,
                BulkCopyTimeout = 120
            };

            foreach (DataColumn col in dt.Columns)
                bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);

            await bulk.WriteToServerAsync(dt);
            return dt.Rows.Count;
        }

        private static string Norm(string s) =>
            Regex.Replace((s ?? "").ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD), @"[\u0300-\u036f]", "").Replace(" ", "");

        /// <summary>
        /// Busca la fila del encabezado y mapea las columnas esperadas a sus índices (1-based) correspondientes en el Excel.
        /// </summary>
        private static (int FilaEncabezado, Dictionary<string, int> Mapeo) ObtenerMapeoColumnas(IXLWorksheet ws, string[] columnasEsperadas)
        {
            // Buscar en las primeras 5 filas una que coincida con al menos 3 columnas esperadas
            for (int r = 1; r <= 5; r++)
            {
                var row = ws.Row(r);
                var celdas = row.CellsUsed().Select(c => new { Col = c.Address.ColumnNumber, Val = Norm(c.GetString()) }).ToList();
                
                var mapeoTemp = new Dictionary<string, int>();
                foreach (var exp in columnasEsperadas)
                {
                    var expNorm = Norm(exp);
                    // 1. Match exacto
                    var match = celdas.FirstOrDefault(c => c.Val == expNorm);
                    // 2. Match por contención precisa (la celda del Excel contiene la cadena esperada)
                    if (match == null)
                        match = celdas.FirstOrDefault(c => c.Val.Contains(expNorm));
                    
                    if (match != null)
                        mapeoTemp[exp] = match.Col;
                }

                if (mapeoTemp.Count >= 3)
                    return (r, mapeoTemp);
            }

            // Fallback: Mapeo secuencial 1-based (asume fila 1 es encabezado, omitir fila 1)
            var fallbackMapeo = new Dictionary<string, int>();
            for (int i = 0; i < columnasEsperadas.Length; i++)
                fallbackMapeo[columnasEsperadas[i]] = i + 1;
            return (1, fallbackMapeo);
        }

        private static string? GetVal(IXLRow row, Dictionary<string, int> mapeo, string columna)
        {
            if (mapeo.TryGetValue(columna, out int colIdx))
            {
                var val = row.Cell(colIdx).GetString()?.Trim();
                return string.IsNullOrEmpty(val) ? null : val;
            }
            return null;
        }

        // ── Leer JÓVENES ────────────────────────────────────────────────────
        private static DataTable LeerJovenes(XLWorkbook wb, int? iCveEstado)
        {
            var ws = GetWorksheet(wb, HojasJovenes);
            var dt = new DataTable();
            dt.Columns.Add("sucursal");
            dt.Columns.Add("folio_postulacion");
            dt.Columns.Add("estatus_postulacion");
            dt.Columns.Add("folio_aprendiz");
            dt.Columns.Add("nombre");
            dt.Columns.Add("telefono");
            dt.Columns.Add("curp");
            dt.Columns.Add("correo");
            dt.Columns.Add("fecha_inicio");
            dt.Columns.Add("nombre_tutor");
            dt.Columns.Add("nombre_plan");
            dt.Columns.Add("iCveEstado", typeof(object));

            var esperadas = new[] { "Sucursal", "Folio postulación", "Estatus postulación", "Folio del aprendiz", "Nombre", "Telefono", "CURP", "Correo", "Fecha de inicio", "Nombre del tutor", "Nombre del plan" };
            var (filaEncabezado, mapeo) = ObtenerMapeoColumnas(ws, esperadas);

            foreach (var row in ws.RowsUsed())
            {
                if (row.RowNumber() <= filaEncabezado) continue;
                
                var curp = GetVal(row, mapeo, "CURP");
                if (string.IsNullOrEmpty(curp) || curp.Equals("curp", StringComparison.OrdinalIgnoreCase)) continue;

                var nombrePlan = GetVal(row, mapeo, "Nombre del plan");
                if (string.IsNullOrEmpty(nombrePlan)) continue;

                // Requisito: Solo cargar aprendices del plan "El Maíz es la Raíz"
                if (Norm(nombrePlan) != "elmaizeslaraiz") continue;

                dt.Rows.Add(
                    GetVal(row, mapeo, "Sucursal"),
                    GetVal(row, mapeo, "Folio postulación"),
                    GetVal(row, mapeo, "Estatus postulación"),
                    GetVal(row, mapeo, "Folio del aprendiz"),
                    GetVal(row, mapeo, "Nombre"),
                    GetVal(row, mapeo, "Telefono"),
                    curp,
                    GetVal(row, mapeo, "Correo"),
                    GetVal(row, mapeo, "Fecha de inicio"),
                    GetVal(row, mapeo, "Nombre del tutor"),
                    nombrePlan,
                    (object?)iCveEstado ?? DBNull.Value
                );
            }
            return dt;
        }

        // ── Leer TUTORES ────────────────────────────────────────────────────
        private static DataTable LeerTutores(XLWorkbook wb, int? iCveEstado)
        {
            var ws = GetWorksheet(wb, HojasTutores);
            var dt = new DataTable();
            dt.Columns.Add("folio_stps");
            dt.Columns.Add("estatus");
            dt.Columns.Add("nombre");
            dt.Columns.Add("curp");
            dt.Columns.Add("telefonos");
            dt.Columns.Add("correo");
            dt.Columns.Add("iCveEstado", typeof(object));

            var esperadas = new[] { "Folio", "Estatus Tutor", "Nombre", "CURP", "Numeros de contacto", "Correo electrónico" };
            var (filaEncabezado, mapeo) = ObtenerMapeoColumnas(ws, esperadas);

            foreach (var row in ws.RowsUsed())
            {
                if (row.RowNumber() <= filaEncabezado) continue;

                var curp = GetVal(row, mapeo, "CURP");
                if (string.IsNullOrEmpty(curp) || curp.Equals("curp", StringComparison.OrdinalIgnoreCase)) continue;

                dt.Rows.Add(
                    GetVal(row, mapeo, "Folio"),
                    GetVal(row, mapeo, "Estatus Tutor"),
                    GetVal(row, mapeo, "Nombre"),
                    curp,
                    GetVal(row, mapeo, "Numeros de contacto"),
                    GetVal(row, mapeo, "Correo electrónico"),
                    (object?)iCveEstado ?? DBNull.Value
                );
            }
            return dt;
        }

        // ── Leer PLANES ─────────────────────────────────────────────────────
        private static DataTable LeerPlanes(XLWorkbook wb, int? iCveEstado)
        {
            var ws = GetWorksheet(wb, HojasPlanes);
            var dt = new DataTable();
            dt.Columns.Add("folio_plan");
            dt.Columns.Add("nombre_plan");
            dt.Columns.Add("estatus");
            dt.Columns.Add("area_desarrollo");
            dt.Columns.Add("dias");
            dt.Columns.Add("horario");
            dt.Columns.Add("vacantes", typeof(int));
            dt.Columns.Add("folio_tutor");
            dt.Columns.Add("tutor_nombre");
            dt.Columns.Add("iCveEstado", typeof(object));

            var esperadas = new[] { "Folio de plan", "Nombre", "Estatus", "Área de desarrollo", "Días", "Horario", "Número de vacantes", "Folio tutor", "Tutor" };
            var (filaEncabezado, mapeo) = ObtenerMapeoColumnas(ws, esperadas);

            foreach (var row in ws.RowsUsed())
            {
                if (row.RowNumber() <= filaEncabezado) continue;

                var folio = GetVal(row, mapeo, "Folio de plan");
                if (string.IsNullOrEmpty(folio) || folio.Equals("folio de plan", StringComparison.OrdinalIgnoreCase)) continue;

                var nombrePlan = GetVal(row, mapeo, "Nombre");
                if (string.IsNullOrEmpty(nombrePlan)) continue;

                // Requisito: Solo cargar planes con el nombre "El Maíz es la Raíz"
                if (Norm(nombrePlan) != "elmaizeslaraiz") continue;

                int vacantes = 0;
                int.TryParse(GetVal(row, mapeo, "Número de vacantes"), out vacantes);

                dt.Rows.Add(
                    folio,
                    nombrePlan,
                    GetVal(row, mapeo, "Estatus"),
                    GetVal(row, mapeo, "Área de desarrollo"),
                    GetVal(row, mapeo, "Días"),
                    GetVal(row, mapeo, "Horario"),
                    vacantes,
                    GetVal(row, mapeo, "Folio tutor"),
                    GetVal(row, mapeo, "Tutor"),
                    (object?)iCveEstado ?? DBNull.Value
                );
            }
            return dt;
        }

        private static IXLWorksheet GetWorksheet(XLWorkbook wb, string[] nombres)
        {
            foreach (var nombre in nombres)
            {
                if (wb.TryGetWorksheet(nombre, out var ws)) return ws;
            }
            return wb.Worksheet(1);
        }
    }
}
