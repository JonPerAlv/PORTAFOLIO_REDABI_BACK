using ClosedXML.Excel;
using System.IO;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class RevisionService : IRevisionService
    {
        private readonly IRevisionRepository _repository;

        public RevisionService(IRevisionRepository repository)
        {
            _repository = repository;
        }

        public async Task<REDABI_RevisionListaDTO> ObtenerLista(int idUsuario, string? cPestana, int? idEntidad, int? idMunicipio, int? idTecnico, int? idZona, int? idRevisor, string? cBusqueda, int iPagina, int iTamPagina)
        {
            return await _repository.ObtenerLista(idUsuario, cPestana, idEntidad, idMunicipio, idTecnico, idZona, idRevisor, cBusqueda, iPagina, iTamPagina);
        }

        public async Task<REDABI_RevisionDetalleDTO> ObtenerDetalle(int idUsuario, int idComunidad)
        {
            return await _repository.ObtenerDetalle(idUsuario, idComunidad);
        }

        public async Task<List<REDABI_RevisionEdicionDTO>> ObtenerEdicionPermitida(int idUsuario, int idComunidad)
        {
            return await _repository.ObtenerEdicionPermitida(idUsuario, idComunidad);
        }

        public async Task<string?> MarcarRenglon(int idUsuario, REDABI_RevisionRenglonMarcarDTO modelo)
        {
            return await _repository.MarcarRenglon(idUsuario, modelo);
        }

        public async Task<object> CrearObservacion(int idUsuario, REDABI_RevisionCrearObservacionDTO modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.cObservacion))
                throw new Exception("Escribe qué hay que corregir.");
            if (modelo.cObservacion.Length > 1000)
                throw new Exception("La observación no puede pasar de 1000 caracteres.");

            return await _repository.CrearObservacion(idUsuario, modelo);
        }

        private static readonly HashSet<string> AccionesConsulta = new() { "VISOR", "PESTANA", "DESCARGA", "ZIP_REVISION", "ZIP_PRODUCTOR" };

        public async Task<bool> RegistrarConsultaDocumento(int idUsuario, int? idRol, REDABI_RevisionConsultaDocumentoDTO modelo, string? cIP, string? cUserAgent)
        {
            if (!AccionesConsulta.Contains(modelo.cAccion ?? ""))
                throw new Exception("Acción de consulta no válida.");

            return await _repository.RegistrarConsultaDocumento(idUsuario, idRol, modelo, cIP, cUserAgent);
        }

        public async Task<bool> Dictaminar(int idUsuario, int idObservacion, REDABI_RevisionDictaminarDTO modelo)
        {
            if (modelo.cObservacion?.Length > 1000)
                throw new Exception("La observación no puede pasar de 1000 caracteres.");

            return await _repository.Dictaminar(idUsuario, idObservacion, modelo);
        }

        public async Task<string> Aprobar(int idUsuario, int idComunidad)
        {
            return await _repository.Aprobar(idUsuario, idComunidad);
        }

        public async Task<int> MandarCorreccion(int idUsuario, int idComunidad)
        {
            return await _repository.MandarCorreccion(idUsuario, idComunidad);
        }

        public async Task<string?> QuitarObservacion(int idUsuario, int idObservacion)
        {
            return await _repository.QuitarObservacion(idUsuario, idObservacion);
        }

        public async Task<int> EnviarCorreccion(int idUsuario, int idComunidad)
        {
            return await _repository.EnviarCorreccion(idUsuario, idComunidad);
        }

        public async Task<int> Enviar(int idUsuario, int idComunidad)
        {
            return await _repository.Enviar(idUsuario, idComunidad);
        }

        public async Task<bool> Retirar(int idUsuario, int idComunidad)
        {
            return await _repository.Retirar(idUsuario, idComunidad);
        }

        public async Task<REDABI_RevisionBandejaDTO> ObtenerBandeja(int idUsuario)
        {
            return await _repository.ObtenerBandeja(idUsuario);
        }

        /// <summary>
        /// Todo el lote viaja en una sola llamada y el SP lo aplica en una transacción: a diferencia de
        /// las transferencias (una petición por comunidad), no puede quedar a medias.
        /// </summary>
        public async Task<REDABI_RevisionAsignarResultadoDTO> AsignarLote(int idUsuario, REDABI_RevisionAsignarLoteDTO modelo)
        {
            var comunidades = (modelo?.comunidades ?? new List<int>()).Where(c => c > 0).Distinct().ToList();
            if (comunidades.Count == 0)
                throw new InvalidOperationException("Selecciona al menos una comunidad.");
            if (comunidades.Count > 5000)
                throw new InvalidOperationException("Asigna como máximo 5,000 comunidades a la vez.");
            return await _repository.AsignarLote(idUsuario, modelo!.iCveUsuarioDestino, string.Join(",", comunidades));
        }

        public async Task<List<REDABI_RevisionSeguimientoDTO>> ObtenerSeguimiento(int idUsuario, DateTime? dFecha)
        {
            return await _repository.ObtenerSeguimiento(idUsuario, dFecha);
        }

        public async Task<REDABI_RevisionCorteDTO> ObtenerCorte(int idUsuario)
        {
            return await _repository.ObtenerCorte(idUsuario);
        }

        /// <summary>El SP valida jefe y formato (50070 / 50071); aquí solo se limpia el texto.</summary>
        public async Task<REDABI_RevisionCorteDTO> GuardarCorte(int idUsuario, REDABI_RevisionCorteGuardarDTO modelo)
        {
            var cHora = string.IsNullOrWhiteSpace(modelo?.cHora) ? null : modelo!.cHora!.Trim();
            return await _repository.GuardarCorte(idUsuario, cHora);
        }

        public async Task<REDABI_RevisionAperturasDTO> ObtenerAperturas(int idUsuario, int idComunidad)
        {
            return await _repository.ObtenerAperturas(idUsuario, idComunidad);
        }

        public async Task<object> AbrirApertura(int idUsuario, REDABI_RevisionAperturaAbrirDTO modelo)
        {
            return await _repository.AbrirApertura(idUsuario, modelo);
        }

        public async Task<bool> CerrarApertura(int idUsuario, int idApertura)
        {
            return await _repository.CerrarApertura(idUsuario, idApertura);
        }

        public async Task<REDABI_RevisionReporteDTO> ObtenerReporte(int idUsuario)
        {
            return await _repository.ObtenerReporte(idUsuario);
        }

        public async Task<REDABI_AsignacionTecnicosDTO> ObtenerTecnicosCZ(int idEntidad)
        {
            return await _repository.ObtenerTecnicosCZ(idEntidad);
        }

        public async Task<int> GuardarTecnicosCZ(int idUsuarioCZ, REDABI_AsignacionGuardarDTO modelo, int idUsuarioRegistro)
        {
            return await _repository.GuardarTecnicosCZ(idUsuarioCZ, modelo, idUsuarioRegistro);
        }

        public async Task<REDABI_RevisionFiltrosDTO> ObtenerFiltros(int idUsuario, int idEntidad)
        {
            return await _repository.ObtenerFiltros(idUsuario, idEntidad);
        }

        public async Task<REDABI_NotificacionesCampanaDTO> ObtenerNotificaciones(int idUsuario, int idRol, int? idTecnico, int? idEntidad)
        {
            var items = await _repository.ObtenerNotificaciones(idUsuario, idRol, idTecnico, idEntidad);

            var respuesta = new REDABI_NotificacionesCampanaDTO();
            respuesta.ParaCorregir = items.Where(x => x.cCategoria == "PARA_CORREGIR").ToList();
            respuesta.TeRegresaron = items.Where(x => x.cCategoria == "TE_REGRESARON").ToList();

            // Total de notificaciones operativas
            respuesta.Total = respuesta.ParaCorregir.Sum(x => x.iTotalObservaciones)
                            + respuesta.TeRegresaron.Sum(x => x.iTotalObservaciones);

            return respuesta;
        }

        public async Task<object> GuardarPersonasProductoras(int idUsuario, REDABI_RevisionGuardarProductoresDTO modelo)
        {
            return await _repository.GuardarPersonasProductoras(idUsuario, modelo);
        }

        public async Task<byte[]> GenerarExcelAvanzaDia(int idUsuario, DateTime fecha, DateTime? fechaFin = null)
        {
            var filas = await _repository.ObtenerReporteAvanzaDia(idUsuario, fecha, fechaFin);
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Avanza");

            string[] headers = new[]
            {
                "No.", "ID COMUNIDAD MILPERA", "NOMBRE COMUNIDAD MILPERA", "CVE_ENT", "ESTADO",
                "CVE_MUN", "MUNICIPIO", "CVE_LOC", "LOCALIDAD", "NO. DE PERSONAS PRODUCTORAS",
                "MONTO AUTORIZADO (MXN)", "NOMBRE DE TITULAR DE LA PRESIDENCIA", "CURP DE TITULAR DE LA PRESIDENCIA",
                "NOMBRE DE TITULAR DE LA TESORERIA", "CURP DE TITULAR DE LA TESORERIA", "TÉCNICO TERRITORIAL RESPONSABLE",
                "REVISÓ", "FECHA DE REVISIÓN", "HORA", "DÍA DE CORTE"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(1, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#611323");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int row = 2;
            foreach (var f in filas)
            {
                ws.Cell(row, 1).Value = f.No;
                ws.Cell(row, 2).SetValue(f.IDComunidadMilpera ?? "");
                ws.Cell(row, 3).SetValue(f.NombreComunidadMilpera ?? "");
                ws.Cell(row, 4).SetValue(f.CVE_ENT ?? "");
                ws.Cell(row, 5).SetValue(f.Estado ?? "");
                ws.Cell(row, 6).SetValue(f.CVE_MUN ?? "");
                ws.Cell(row, 7).SetValue(f.Municipio ?? "");
                ws.Cell(row, 8).SetValue(f.CVE_LOC ?? "");
                ws.Cell(row, 9).SetValue(f.Localidad ?? "");
                ws.Cell(row, 10).Value = f.NoPersonasProductoras;
                ws.Cell(row, 11).Value = f.MontoAutorizado;
                ws.Cell(row, 11).Style.NumberFormat.Format = "$#,##0.00";
                ws.Cell(row, 12).SetValue(f.NombrePresidencia ?? "");
                ws.Cell(row, 13).SetValue(f.CurpPresidencia ?? "");
                ws.Cell(row, 14).SetValue(f.NombreTesoreria ?? "");
                ws.Cell(row, 15).SetValue(f.CurpTesoreria ?? "");
                ws.Cell(row, 16).SetValue(f.TecnicoResponsable ?? "");
                ws.Cell(row, 17).SetValue(f.Reviso ?? "");
                PonerFechaHora(ws, row, 18, f.dFechaRevision);
                PonerDia(ws, row, 20, f.dDiaCorte);
                row++;
            }

            ws.Columns().AdjustToContents();
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<byte[]> GenerarExcelNoAvanzaDia(int idUsuario, DateTime fecha, DateTime? fechaFin = null)
        {
            var filas = await _repository.ObtenerReporteNoAvanzaDia(idUsuario, fecha, fechaFin);
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("NO AVANZA");

            string[] headers = new[]
            {
                "No.", "ID COMUNIDAD MILPERA", "ID REDMAÍZ", "VALIDACION", "NOMBRE COMUNIDAD MILPERA",
                "CVE_ENT", "ESTADO", "CVE_MUN", "MUNICIPIO", "CVE_LOC",
                "LOCALIDAD", "PRODUCTORES REGISTRADOS", "PRODUCTORES EN ACTA", "DIFERENCIA (ACTA - REGISTRADOS)", "MONTO AUTORIZADO (MXN)",
                "NOMBRE DE TITULAR DE LA PRESIDENCIA", "CURP DE TITULAR DE LA PRESIDENCIA", "NOMBRE DE TITULAR DE LA TESORERIA", "CURP DE TITULAR DE LA TESORERIA", "TÉCNICO TERRITORIAL RESPONSABLE",
                "ID_REMESA", "OFICIO", "ANEXO V", "ANEXO VII", "EXPEDIENTE PRODUCTORES",
                "REVISÓ", "FECHA DE REVISIÓN", "HORA", "Nº Integrantes - baja", "Modificación en el Monto del apoyo", "OBSERVACIONES",
                "DÍA DE CORTE"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(1, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#611323");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int row = 2;
            foreach (var f in filas)
            {
                ws.Cell(row, 1).Value = f.No;
                ws.Cell(row, 2).SetValue(f.IDComunidadMilpera ?? "");
                ws.Cell(row, 3).SetValue(f.IDRedmaiz ?? "");
                // Todas las filas de este reporte son comunidades observadas.
                ws.Cell(row, 4).SetValue("NO AVANZA");
                ws.Cell(row, 5).SetValue(f.NombreComunidadMilpera ?? "");
                ws.Cell(row, 6).SetValue(f.CVE_ENT ?? "");
                ws.Cell(row, 7).SetValue(f.Estado ?? "");
                ws.Cell(row, 8).SetValue(f.CVE_MUN ?? "");
                ws.Cell(row, 9).SetValue(f.Municipio ?? "");
                ws.Cell(row, 10).SetValue(f.CVE_LOC ?? "");
                ws.Cell(row, 11).SetValue(f.Localidad ?? "");
                // Sin captura del acta, acta y diferencia quedan vacías: un 0 se leería como dato.
                ws.Cell(row, 12).Value = f.ProductoresRegistrados;
                ws.Cell(row, 13).Value = f.ProductoresActa;
                ws.Cell(row, 14).Value = f.Diferencia;
                ws.Cell(row, 15).Value = f.MontoAutorizado;
                ws.Cell(row, 15).Style.NumberFormat.Format = "$#,##0.00";
                ws.Cell(row, 16).SetValue(f.NombrePresidencia ?? "");
                ws.Cell(row, 17).SetValue(f.CurpPresidencia ?? "");
                ws.Cell(row, 18).SetValue(f.NombreTesoreria ?? "");
                ws.Cell(row, 19).SetValue(f.CurpTesoreria ?? "");
                ws.Cell(row, 20).SetValue(f.TecnicoResponsable ?? "");
                ws.Cell(row, 21).SetValue(f.ID_REMESA ?? "");
                ws.Cell(row, 22).SetValue(f.Oficio ?? "");
                ws.Cell(row, 23).SetValue(f.AnexoV ?? "NO CARGADO");
                ws.Cell(row, 24).SetValue(f.AnexoVII ?? "NO CARGADO");
                ws.Cell(row, 25).SetValue(f.ExpedienteProductores ?? "NO CARGADO");
                ws.Cell(row, 26).SetValue(f.Reviso ?? "");
                PonerFechaHora(ws, row, 27, f.dFechaRevision);
                ws.Cell(row, 29).SetValue(f.NumIntegrantesBaja?.ToString() ?? "");
                ws.Cell(row, 30).SetValue(f.ModificacionMontoApoyo?.ToString() ?? "");
                ws.Cell(row, 31).SetValue(f.Observaciones ?? "");
                PonerDia(ws, row, 32, f.dDiaCorte);
                row++;
            }

            ws.Columns().AdjustToContents();
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// Fecha y hora en dos celdas para que Excel filtre por día; el SP ya la manda en hora del centro.
        /// Con el SP anterior al script 44 no llega y las dos quedan vacías.
        /// </summary>
        private static void PonerFechaHora(IXLWorksheet ws, int row, int col, DateTime? fecha)
        {
            if (!fecha.HasValue) return;
            ws.Cell(row, col).Value = fecha.Value.Date;
            ws.Cell(row, col).Style.NumberFormat.Format = "dd/mm/yyyy";
            ws.Cell(row, col + 1).Value = fecha.Value.TimeOfDay;
            ws.Cell(row, col + 1).Style.NumberFormat.Format = "hh:mm";
        }

        /// <summary>
        /// Día al que se contó el movimiento según el corte de la etapa (script 50). Va al final de la
        /// hoja para no correr las columnas del formato; vacía si el SP todavía no la manda.
        /// </summary>
        private static void PonerDia(IXLWorksheet ws, int row, int col, DateTime? dia)
        {
            if (!dia.HasValue) return;
            ws.Cell(row, col).Value = dia.Value.Date;
            ws.Cell(row, col).Style.NumberFormat.Format = "dd/mm/yyyy";
        }
    }
}
