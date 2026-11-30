using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class JcfRepository : IJcfRepository
    {
        private readonly admin_REDABIContext _dbContext;

        public JcfRepository(admin_REDABIContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<JcfCargaDTO>> ListarCargasAnterioresAsync()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryAsync<JcfCargaDTO>(
                "jcf.SP_ListarCargasAnteriores", commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        /// <summary>
        /// Dice si ese archivo ya se cargo antes, por hash y tipo.
        ///
        /// Existe para poder preguntarlo ANTES de tocar staging: ProcesarCargaAsync
        /// tambien lo revisa, pero para entonces el bulk loader ya trunco las tablas y
        /// escribio el archivo nuevo, asi que el usuario veia un error de duplicado
        /// sobre un staging que ya habia sido reemplazado.
        /// </summary>
        public async Task<bool> ExisteHashCargaAsync(string hash, string tipoArchivo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var total = await connection.ExecuteScalarAsync<int>(
                "jcf.SP_ExisteHashCarga",
                new { cHash = hash, cTipoArchivo = tipoArchivo },
                commandType: CommandType.StoredProcedure);
            return total > 0;
        }

        /// <summary>
        /// Registra la carga en jcf.cargas_hash.
        ///
        /// fechaCorte es la fecha del padron al que corresponde el archivo, que no tiene
        /// por que ser el dia en que se sube: la declara el usuario en la pantalla. Se
        /// acepta en ISO (yyyy-MM-dd), que es lo que manda un input type="date", y en el
        /// dd/MM/yyyy que mandaba la version anterior del front. Lo que no se entienda se
        /// guarda como NULL en vez de reventar la carga: la fecha es un dato de contexto,
        /// no la carga misma.
        /// </summary>
        public async Task<JcfResultadoCargaDTO> ProcesarCargaAsync(string nombreArchivo, string tipoArchivo, string hash, int totalFilas, string fechaCorte, int iCveEstado)
        {
            var result = new JcfResultadoCargaDTO();
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            // El SP vuelve a revisar el hash y responde bRegistrada = 0 si ya estaba:
            // ExisteHashCargaAsync se pregunta antes, pero dos cargas pueden cruzarse.
            var registrada = await connection.ExecuteScalarAsync<bool>(
                "jcf.SP_RegistrarCarga",
                new
                {
                    cNombreArchivo = nombreArchivo,
                    cTipoArchivo   = tipoArchivo,
                    cHash          = hash,
                    iTotalFilas    = totalFilas,
                    iCveEstado     = iCveEstado,
                    dFechaCorte    = ParsearFechaCorte(fechaCorte)
                },
                commandType: CommandType.StoredProcedure);
            if (!registrada)
            {
                result.cMensaje = "HASH_DUPLICADO";
                return result;
            }
            result.iNuevasVinculaciones = totalFilas;
            result.cMensaje = "Carga registrada en staging correctamente.";
            return result;
        }

        /// <summary>
        /// Interpreta la fecha de corte que llega del formulario. Devuelve null si viene
        /// vacia o en un formato que no se reconoce.
        /// </summary>
        private static DateTime? ParsearFechaCorte(string fechaCorte)
        {
            if (string.IsNullOrWhiteSpace(fechaCorte)) return null;

            string[] formatos = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
            if (DateTime.TryParseExact(fechaCorte.Trim(), formatos,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
                return fecha.Date;

            return null;
        }

        public async Task<List<JcfCatalogoEstadoDTO>> ObtenerCatalogoEstadosAsync()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryAsync<JcfCatalogoEstadoDTO>(
                "jcf.SP_ObtenerCatalogoEstados", commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<List<JcfExcepcionDTO>> ListarExcepcionesAsync()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryAsync<JcfExcepcionDTO>(
                "jcf.SP_ListarExcepciones", commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<bool> ResolverExcepcionAsync(int iCveExcepcion, bool bAprobada)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveExcepcion", iCveExcepcion);
            parameters.Add("@bAprobada", bAprobada);
            await connection.ExecuteAsync(
                "jcf.SP_ResolverExcepcion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<JcfTableroEnlaceDTO> ObtenerTableroEnlaceAsync(int iCveEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@entidadId", iCveEntidad);
            return await connection.QueryFirstOrDefaultAsync<JcfTableroEnlaceDTO>(
                "jcf.SP_ObtenerTableroEnlace", parameters, commandType: CommandType.StoredProcedure) ?? new JcfTableroEnlaceDTO();
        }

        public async Task<JcfTableroNacionalDTO> ObtenerTableroNacionalAsync(int? iCveEstado = null, int? iCveMunicipio = null)
        {
            var dto = new JcfTableroNacionalDTO();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ObtenerTableroNacional";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var p1 = cmd.CreateParameter(); p1.ParameterName = "@iCveEstado"; p1.Value = (object?)iCveEstado ?? DBNull.Value; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@iCveMunicipio"; p2.Value = (object?)iCveMunicipio ?? DBNull.Value; cmd.Parameters.Add(p2);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // Primer Result Set: Totales y FechaCorte
                    if (await reader.ReadAsync())
                    {
                        dto.iTotalAprendices = Convert.ToInt32(reader["TotalAprendices"]);
                        dto.iTotalTutores = Convert.ToInt32(reader["TotalTutores"]);
                        dto.iTotalBajasProcesadas = Convert.ToInt32(reader["TotalBajas"]);
                        dto.iExcepcionesPendientes = Convert.ToInt32(reader["TotalExcepciones"]);
                        dto.dFechaCorte = reader["FechaCorte"] == DBNull.Value ? null : reader["FechaCorte"].ToString();
                    }

                    // Segundo Result Set: Resumen de Bajas
                    if (await reader.NextResultAsync() && await reader.ReadAsync())
                    {
                        // iCanceladas la agrega un script del SP que se aplica aparte del
                        // despliegue: sin la guarda, el tablero entero se cae por una columna
                        // que aun no existe.
                        bool traeCanceladas = false;
                        for (int i = 0; i < reader.FieldCount; i++)
                            if (reader.GetName(i) == "iCanceladas") { traeCanceladas = true; break; }

                        dto.bajas = new JcfResumenBajasDTO
                        {
                            iSolicitadas = Convert.ToInt32(reader["iSolicitadas"]),
                            iVerificadas = Convert.ToInt32(reader["iVerificadas"]),
                            iTramitadasPendientes = Convert.ToInt32(reader["iTramitadasPendientes"]),
                            iConfirmadas = Convert.ToInt32(reader["iConfirmadas"]),
                            iDevueltas = Convert.ToInt32(reader["iDevueltas"]),
                            iAntiguedadMaxDias = Convert.ToInt32(reader["iAntiguedadMaxDias"]),
                            // La solicitud que el joven se llevo al salir del archivo sin que
                            // nadie la dictaminara. El SP la devuelve desde el script del
                            // tablero; sin este mapeo el front la ve siempre en cero.
                            iCanceladas = traeCanceladas ? Convert.ToInt32(reader["iCanceladas"]) : 0
                        };
                    }

                    // Tercer Result Set: Motivos Frecuentes
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            dto.motivosFrecuentes.Add(new JcfMotivoConteoDTO
                            {
                                cMotivo = reader["cMotivo"].ToString() ?? "",
                                iConteo = Convert.ToInt32(reader["iConteo"])
                            });
                        }
                    }

                    // Cuarto Result Set: jovenes por sexo y grupo de edad. Lo agrega un
                    // script que se aplica aparte; sin el, NextResult da false y la lista
                    // queda vacia.
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            dto.gruposEdad.Add(new JcfGrupoEdadDTO
                            {
                                cGrupoEdad = reader["cGrupoEdad"].ToString() ?? "",
                                iOrden = Convert.ToInt32(reader["iOrden"]),
                                iHombres = Convert.ToInt32(reader["iHombres"]),
                                iMujeres = Convert.ToInt32(reader["iMujeres"])
                            });
                        }
                    }

                    // Quinto Result Set: desglose del perfil. Mismo caso que el cuarto: sin
                    // el script, perfilAgregado se queda en ceros. Un porcentaje sin base
                    // (cero mujeres, cero con sede) llega NULL y se deja en cero.
                    if (await reader.NextResultAsync() && await reader.ReadAsync())
                    {
                        decimal Pct(string campo) => reader[campo] == DBNull.Value ? 0 : Convert.ToDecimal(reader[campo]);
                        dto.perfilAgregado = new JcfPerfilAgregadoDTO
                        {
                            iPerfilesCompletos = Convert.ToInt32(reader["iPerfilesCompletos"]),
                            iLenguaIndigena = Convert.ToInt32(reader["iLenguaIndigena"]),
                            iEscolaridadSuperior = Convert.ToInt32(reader["iEscolaridadSuperior"]),
                            iMujeres = Convert.ToInt32(reader["iMujeres"]),
                            iMadresSolteras = Convert.ToInt32(reader["iMadresSolteras"]),
                            iConSede = Convert.ToInt32(reader["iConSede"]),
                            iSedeDistinta = Convert.ToInt32(reader["iSedeDistinta"]),
                            dLenguaIndigenaPct = Pct("dLenguaIndigenaPct"),
                            dEscolaridadSuperiorPct = Pct("dEscolaridadSuperiorPct"),
                            dMadresSolterasPct = Pct("dMadresSolterasPct"),
                            dSedeDistintaPct = Pct("dSedeDistintaPct")
                        };
                    }
                }
            }
            conn.Close();
            return dto;
        }



        public async Task<List<JcfTutorDTO>> ListarPadronTutoresAsync(int? iCveTecnico = null)
        {
            var list = new List<JcfTutorDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarPadronTutores";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                
                var param = cmd.CreateParameter();
                param.ParameterName = "@tecnicoId";
                param.Value = (object?)iCveTecnico ?? DBNull.Value;
                cmd.Parameters.Add(param);
                
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // iBajasHistoricas la agrega un script del SP que se aplica aparte del
                    // despliegue: si el back llega primero, el padron sale con cero en vez
                    // de caerse por una columna que aun no existe.
                    bool traeBajasHistoricas = false, traeComunidades = false, traePerfilesCompletos = false, traeComunidadesPorProductores = false;
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        if (reader.GetName(i) == "iBajasHistoricas") traeBajasHistoricas = true;
                        if (reader.GetName(i) == "iComunidadesRedmaiz") traeComunidades = true;
                        if (reader.GetName(i) == "iPerfilesCompletos") traePerfilesCompletos = true;
                        if (reader.GetName(i) == "iComunidades0Productores") traeComunidadesPorProductores = true;
                    }

                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfTutorDTO
                        {
                            iCveTutor = Convert.ToInt32(reader["iCveTutor"]),
                            cNombreCompleto = reader["cNombreCompleto"].ToString(),
                            cCURP = reader["cCURP"].ToString(),
                            cFolioSTPS = reader["cFolioSTPS"] == DBNull.Value ? null : reader["cFolioSTPS"].ToString(),
                            cEntidad = reader["cEntidad"].ToString(),
                            cMunicipio = reader["cMunicipio"].ToString(),
                            iAprendicesActuales = Convert.ToInt32(reader["iAprendicesActuales"]),
                            iCapacidadMaxima = Convert.ToInt32(reader["iCapacidadMaxima"]),
                            iGuardianesValidados = Convert.ToInt32(reader["iGuardianesValidados"]),
                            dPerfilPct = Convert.ToDecimal(reader["dPerfilPct"]),
                            iBajasEnCurso = Convert.ToInt32(reader["iBajasEnCurso"]),
                            iBajasHistoricas = traeBajasHistoricas ? Convert.ToInt32(reader["iBajasHistoricas"]) : 0,
                            iComunidadesRedmaiz = traeComunidades ? Convert.ToInt32(reader["iComunidadesRedmaiz"]) : 0,
                            iPerfilesCompletos = traePerfilesCompletos ? Convert.ToInt32(reader["iPerfilesCompletos"]) : 0,
                            iComunidades0Productores = traeComunidadesPorProductores ? Convert.ToInt32(reader["iComunidades0Productores"]) : 0,
                            iComunidades1a9Productores = traeComunidadesPorProductores ? Convert.ToInt32(reader["iComunidades1a9Productores"]) : 0,
                            iCveTecnico = reader["iCveTecnico"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveTecnico"]),
                            cNombreTecnico = reader["cNombreTecnico"] == DBNull.Value ? null : reader["cNombreTecnico"].ToString(),
                            cEstatus = reader["cEstatus"].ToString(),

                            // Campos del contrato (Sección 3)
                            cSedeLaboral = reader["cSedeLaboral"] == DBNull.Value ? null : reader["cSedeLaboral"].ToString(),
                            cPrimerApellido = reader["cPrimerApellido"] == DBNull.Value ? null : reader["cPrimerApellido"].ToString(),
                            cSegundoApellido = reader["cSegundoApellido"] == DBNull.Value ? null : reader["cSegundoApellido"].ToString(),
                            cNombre = reader["cNombre"] == DBNull.Value ? null : reader["cNombre"].ToString(),
                            cEstatusJCF = reader["cEstatusJCF"] == DBNull.Value ? null : reader["cEstatusJCF"].ToString(),
                            cFolioPlan = reader["cFolioPlan"] == DBNull.Value ? null : reader["cFolioPlan"].ToString(),
                            cObservaciones = reader["cObservaciones"] == DBNull.Value ? null : reader["cObservaciones"].ToString()
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        public async Task<List<JcfPlanDTO>> ListarPadronPlanesAsync()
        {
            var list = new List<JcfPlanDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarPadronPlanes";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfPlanDTO
                        {
                            iCvePlan = Convert.ToInt32(reader["iCvePlan"]),
                            cFolioPlan = reader["cFolioPlan"].ToString(),
                            cNombrePlan = reader["cNombrePlan"].ToString(),
                            cEstatus = reader["cEstatus"].ToString(),
                            cAreaDesarrollo = reader["cAreaDesarrollo"].ToString(),
                            cDias = reader["cDias"].ToString(),
                            cHorario = reader["cHorario"].ToString(),
                            iVacantes = Convert.ToInt32(reader["iVacantes"]),
                            iCveTutor = reader["iCveTutor"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveTutor"]),
                            cNombreTutor = reader["cNombreTutor"].ToString()
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        public async Task<bool> CrearTutorAsync(JcfTutorDTO tutor)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_CrearTutor";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@cCURP"; p1.Value = tutor.cCURP ?? ""; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@cFolioSTPS"; p2.Value = tutor.cFolioSTPS ?? ""; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@cNombre"; p3.Value = tutor.cNombreCompleto ?? ""; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@cEstatus"; p4.Value = tutor.cEstatus ?? "ACTIVO"; cmd.Parameters.Add(p4);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> CrearPlanAsync(JcfPlanDTO plan)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_CrearPlan";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@cFolioPlan"; p1.Value = plan.cFolioPlan ?? ""; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@cNombrePlan"; p2.Value = plan.cNombrePlan ?? ""; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@cAreaDesarrollo"; p3.Value = plan.cAreaDesarrollo ?? ""; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@cDias"; p4.Value = plan.cDias ?? ""; cmd.Parameters.Add(p4);
                var p5 = cmd.CreateParameter(); p5.ParameterName = "@cHorario"; p5.Value = plan.cHorario ?? ""; cmd.Parameters.Add(p5);
                var p6 = cmd.CreateParameter(); p6.ParameterName = "@iVacantes"; p6.Value = plan.iVacantes; cmd.Parameters.Add(p6);
                var p7 = cmd.CreateParameter(); p7.ParameterName = "@iCveTutor"; p7.Value = (object?)plan.iCveTutor ?? DBNull.Value; cmd.Parameters.Add(p7);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<List<JcfAprendizDTO>> ListarPadronTecnicoAsync(int iCveTecnico)
        {
            var list = new List<JcfAprendizDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarPadronTecnico";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var p = cmd.CreateParameter(); p.ParameterName = "@tecnicoId"; p.Value = iCveTecnico; cmd.Parameters.Add(p);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // Las columnas de comunidad las agrega un script del SP que se aplica
                    // aparte del despliegue del back. Si el back llega primero, el padron
                    // sigue saliendo (sin comunidad) en vez de caerse por una columna que
                    // aun no existe.
                    bool traeComunidad = false, traeMunicipio = false;
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        if (reader.GetName(i) == "cNombreComunidad") traeComunidad = true;
                        if (reader.GetName(i) == "cDescMunicipio") traeMunicipio = true;
                    }

                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfAprendizDTO
                        {
                            iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),
                            iCveComunidad = traeComunidad && reader["iCveComunidad"] != DBNull.Value ? Convert.ToInt32(reader["iCveComunidad"]) : (int?)null,
                            cNombreComunidad = traeComunidad && reader["cNombreComunidad"] != DBNull.Value ? reader["cNombreComunidad"].ToString() : null,
                            cDescMunicipio = traeMunicipio && reader["cDescMunicipio"] != DBNull.Value ? reader["cDescMunicipio"].ToString() : null,
                            cNombreCompleto = reader["cNombreCompleto"] == DBNull.Value ? null : reader["cNombreCompleto"].ToString(),
                            cCURP = reader["cCURP"] == DBNull.Value ? null : reader["cCURP"].ToString(),
                            cFolio = reader["cFolio"] == DBNull.Value ? null : reader["cFolio"].ToString(),
                            cEntidad = reader["cEntidad"] == DBNull.Value ? null : reader["cEntidad"].ToString(),
                            cEstatusVinculacion = reader["cEstatusVinculacion"] == DBNull.Value ? null : reader["cEstatusVinculacion"].ToString(),
                            dPorcentajeAnexoB = Convert.ToDecimal(reader["dPorcentajeAnexoB"]),
                            iCveTutor = reader["iCveTutor"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveTutor"]),
                            cNombreTutor = reader["cNombreTutor"] == DBNull.Value ? null : reader["cNombreTutor"].ToString(),
                            iCveTecnico = reader["iCveTecnico"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveTecnico"]),
                            cNombreTecnico = reader["cNombreTecnico"] == DBNull.Value ? null : reader["cNombreTecnico"].ToString()
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        /// <summary>
        /// Distancia entre la localidad de residencia del Anexo B y la Comunidad Milpera
        /// asignada. El calculo geodesico vive en jcf.SP_ListarDistanciaResidencia, no
        /// aqui: cruza con Cat_Localidades, y ese cruce no debe correr en el camino del
        /// padron general (ListarPadronTecnicoAsync), que usan tambien tecnico y enlace.
        /// </summary>
        public async Task<List<JcfDistanciaResidenciaDTO>> ListarDistanciaResidenciaAsync()
        {
            var list = new List<JcfDistanciaResidenciaDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarDistanciaResidencia";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // Las tres columnas descriptivas las agrega un script del SP que se
                    // aplica aparte del despliegue del back; sin ellas la cifra sigue saliendo.
                    bool traeLocalidades = false;
                    for (int i = 0; i < reader.FieldCount; i++)
                        if (reader.GetName(i) == "cLocalidadResidencia") { traeLocalidades = true; break; }
                    string? Texto(string col) => traeLocalidades && reader[col] != DBNull.Value ? reader[col].ToString() : null;

                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfDistanciaResidenciaDTO
                        {
                            iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),
                            dDistanciaKm = reader["dDistanciaKm"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["dDistanciaKm"]),
                            bMismaLocalidad = Convert.ToBoolean(reader["bMismaLocalidad"]),
                            cNombreComunidad = Texto("cNombreComunidad"),
                            cLocalidadComunidad = Texto("cLocalidadComunidad"),
                            cLocalidadResidencia = Texto("cLocalidadResidencia")
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        /// <summary>
        /// Causales de baja. El catalogo vive en la base desde el script de bajas; antes
        /// estaba hardcodeado en el componente de Angular, que mandaba la clave sin que
        /// nada la validara.
        /// </summary>
        public async Task<List<JcfMotivoBajaDTO>> ObtenerCatalogoMotivoBajaAsync(bool bSoloActivos = true)
        {
            var list = new List<JcfMotivoBajaDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ObtenerCatalogoMotivoBaja";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@bSoloActivos"; p.Value = bSoloActivos; cmd.Parameters.Add(p);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfMotivoBajaDTO
                        {
                            iCveMotivoBaja = Convert.ToInt32(reader["iCveMotivoBaja"]),
                            cDescMotivoBaja = reader["cDescMotivoBaja"].ToString() ?? string.Empty,
                            bActivo = Convert.ToBoolean(reader["bActivo"]),
                            bRequiereEvidencia = Convert.ToBoolean(reader["bRequiereEvidencia"])
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        /// <summary>
        /// Registra la solicitud del tecnico, en estatus SOLICITADA.
        ///
        /// Las cuatro validaciones van en el mismo batch que el INSERT y no en C# para que
        /// entre la comprobacion y la insercion no quepa otra solicitud del mismo joven.
        /// Los THROW suben por HandleAsync y llegan al front como el 'msg' de la respuesta.
        ///
        /// El motivo llega como clave del catalogo. Antes viajaba como texto libre y, si no
        /// coincidia con nada, el SQL lo convertia en silencio en la clave 4 (baja
        /// voluntaria): eso ensuciaba el conteo de motivos del tablero nacional.
        ///
        /// La pertenencia del joven al tecnico se resuelve igual que en
        /// SP_ListarPadronTecnico, por dos caminos: la clave directa del maestro o el tutor
        /// emparejado con el tecnico por CURP. Hoy solo funciona el segundo, porque
        /// JCF_AprendicesMaster.iCveTecnico esta vacia en las 2,862 filas activas; comprobar
        /// solo esa columna rechazaba todas las solicitudes.
        /// </summary>
        public async Task<bool> SolicitarBajaAsync(JcfSolicitudBajaDTO solicitud)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                // Los nombres tienen que ser los del SP: Dapper arma cada parametro con el
                // nombre de la propiedad, y jcf.SP_SolicitarBaja no tiene @ap ni @motivo.
                // El tecnico no viaja: el procedimiento no lo recibe, la solicitud lo
                // resuelve despues por el aprendiz (ListarSolicitudesBajaAsync).
                await connection.ExecuteAsync(
                    "jcf.SP_SolicitarBaja",
                    new
                    {
                        iCveAprendiz        = solicitud.iCveAprendiz,
                        iCveMotivoBaja      = solicitud.iCveMotivoBaja,
                        cObservaciones      = solicitud.cDescripcion ?? "",
                        dFechaEvento        = solicitud.dFechaEvento,
                        iCveUsuarioSolicita = solicitud.iCveTecnico,
                        cFileIdEvidencia        = solicitud.cFileIdEvidencia,
                        cNombreArchivoEvidencia = solicitud.cNombreArchivoEvidencia
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
            return true;
        }

        /// <summary>
        /// Alta (iCveMotivoBaja nulo) o edicion de un motivo del catalogo. El SP nunca borra:
        /// quitar un motivo es bActivo = false, porque las solicitudes viejas lo referencian.
        /// </summary>
        public async Task<int> GuardarMotivoBajaAsync(int? iCveMotivoBaja, JcfMotivoBajaDTO motivo)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                return await connection.QuerySingleAsync<int>(
                    "jcf.SP_GuardarMotivoBaja",
                    new
                    {
                        iCveMotivoBaja,
                        cDescMotivoBaja    = motivo.cDescMotivoBaja ?? "",
                        bRequiereEvidencia = motivo.bRequiereEvidencia,
                        bActivo            = iCveMotivoBaja == null || motivo.bActivo
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        /// <summary>
        /// Unica transicion manual del ciclo: el enlace estatal verifica o devuelve, y la
        /// encargada tramita o devuelve. Quien puede hacer que lo determina el estatus
        /// actual de la solicitud, no un parametro.
        /// </summary>
        public async Task<bool> DictaminarBajaAsync(JcfDictamenBajaDTO dictamen)
        {
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                // Los nombres tienen que ser los del SP: Dapper arma los parametros con el
                // nombre de cada propiedad, y jcf.SP_DictaminarBaja no tiene ningun @id.
                await connection.ExecuteAsync(
                    "jcf.SP_DictaminarBaja",
                    new
                    {
                        iCveSolicitudBaja  = dictamen.iCveSolicitudBaja,
                        cDictamen          = (dictamen.cDictamen ?? "").Trim().ToUpperInvariant(),
                        cNotaDictamen      = dictamen.cNota ?? "",
                        iCveUsuarioDictamina = dictamen.iCveUsuario
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
            return true;
        }

        /// <summary>
        /// Solicitudes de baja, filtradas para quien las consulta: el tecnico las suyas
        /// (tecnicoId), el enlace las de su entidad (estadoId), la encargada todas.
        ///
        /// La entidad no esta en la solicitud sino en el joven, por eso el filtro pasa por
        /// JCF_AprendicesMaster. Sin ese filtro la pantalla del enlace mostraba el pais
        /// entero bajo el rotulo de su estado.
        /// </summary>
        public async Task<List<JcfSolicitudBajaDTO>> ListarSolicitudesBajaAsync(int? tecnicoId = null, int? estadoId = null, string? estatus = null)
        {
            var list = new List<JcfSolicitudBajaDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarSolicitudesBaja";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var p = cmd.CreateParameter(); p.ParameterName = "@tecnicoId"; p.Value = (object?)tecnicoId ?? DBNull.Value; cmd.Parameters.Add(p);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@estadoId"; p2.Value = (object?)estadoId ?? DBNull.Value; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@estatus"; p3.Value = string.IsNullOrWhiteSpace(estatus) ? (object)DBNull.Value : estatus.Trim().ToUpperInvariant(); cmd.Parameters.Add(p3);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfSolicitudBajaDTO
                        {
                            iCveSolicitudBaja = Convert.ToInt32(reader["iCveSolicitudBaja"]),
                            iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),
                            cNombreAprendiz = reader["cNombreAprendiz"].ToString(),
                            iCveMotivoBaja = Convert.ToInt32(reader["iCveMotivoBaja"]),
                            cMotivoBaja = reader["cMotivoBaja"].ToString(),
                            cMotivoCatalogo = reader["cMotivoCatalogo"].ToString(),
                            cObservaciones = reader["cObservaciones"].ToString(),
                            cDescripcion = reader["cDescripcion"].ToString(),
                            cNotaEnlace = reader["cNotaEnlace"] == DBNull.Value ? null : reader["cNotaEnlace"].ToString(),
                            iCveTecnico = reader["iCveTecnico"] == DBNull.Value ? 0 : Convert.ToInt32(reader["iCveTecnico"]),
                            cNombreTecnico = reader["cNombreTecnico"].ToString(),
                            iCveEstado = reader["iCveEstado"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveEstado"]),
                            cEntidad = reader["cEntidad"].ToString(),
                            iGuardianesTecnico = Convert.ToInt32(reader["iGuardianesTecnico"]),
                            iCupoMaximoTecnico = Convert.ToInt32(reader["iCupoMaximoTecnico"]),
                            cEstatusDictamen = reader["cEstatusDictamen"].ToString(),
                            cEstatusUltimaCarga = reader["cEstatusUltimaCarga"].ToString(),
                            bAnexoBCompleto = Convert.ToBoolean(reader["bAnexoBCompleto"]),
                            dFechaSolicitud = FechaUtc(reader["dFechaSolicitud"]) ?? DateTime.UtcNow,
                            dFechaEvento = reader["dFechaEvento"] == DBNull.Value ? null : Convert.ToDateTime(reader["dFechaEvento"]),
                            bEsBajaExterna = Convert.ToBoolean(reader["bEsBajaExterna"]),
                            cFileIdEvidencia = reader["cFileIdEvidencia"] == DBNull.Value ? null : reader["cFileIdEvidencia"].ToString(),
                            cNombreArchivoEvidencia = reader["cNombreArchivoEvidencia"] == DBNull.Value ? null : reader["cNombreArchivoEvidencia"].ToString(),
                            cFolioAprendiz = reader["cFolioAprendiz"] == DBNull.Value ? null : reader["cFolioAprendiz"].ToString(),
                            cFolioTutor = reader["cFolioTutor"] == DBNull.Value ? null : reader["cFolioTutor"].ToString()
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        /// <summary>
        /// Padron de bajas: las que ya cerro la reconciliacion, con la marca de si vinieron
        /// del flujo de solicitud o aparecieron solas en el archivo de la STPS.
        ///
        /// La fecha de baja es dFechaConfirmacion de la solicitud y no un campo del maestro:
        /// dFechaUltimaActualizacion se reescribe con cualquier cambio posterior, asi que no
        /// sirve para saber cuando se dio de baja a alguien.
        /// </summary>
        public async Task<List<JcfBajaConfirmadaDTO>> ListarPadronBajasAsync(int? estadoId = null, int? tecnicoId = null, DateTime? desde = null, DateTime? hasta = null)
        {
            var list = new List<JcfBajaConfirmadaDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarPadronBajas";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var p1 = cmd.CreateParameter(); p1.ParameterName = "@iCveEstado"; p1.Value = (object?)estadoId ?? DBNull.Value; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@iCveTecnico"; p2.Value = (object?)tecnicoId ?? DBNull.Value; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@dDesde"; p3.Value = (object?)desde ?? DBNull.Value; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@dHasta"; p4.Value = (object?)hasta ?? DBNull.Value; cmd.Parameters.Add(p4);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfBajaConfirmadaDTO
                        {
                            iCveSolicitudBaja = Convert.ToInt32(reader["iCveSolicitudBaja"]),
                            iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),
                            cNombreAprendiz = reader["cNombreAprendiz"].ToString(),
                            cCURP = reader["cCURP"] == DBNull.Value ? null : reader["cCURP"].ToString(),
                            cMotivoBaja = reader["cMotivoBaja"].ToString(),
                            cDescripcion = reader["cDescripcion"] == DBNull.Value ? null : reader["cDescripcion"].ToString(),
                            bEsBajaExterna = Convert.ToBoolean(reader["bEsBajaExterna"]),
                            iCveTecnico = reader["iCveTecnico"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveTecnico"]),
                            cNombreTecnico = reader["cNombreTecnico"].ToString(),
                            iCveEstado = reader["iCveEstado"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["iCveEstado"]),
                            cEntidad = reader["cEntidad"].ToString(),
                            dFechaSolicitud = FechaUtc(reader["dFechaSolicitud"]),
                            dFechaConfirmacion = FechaUtc(reader["dFechaConfirmacion"])
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }

        /// <summary>
        /// Lo que el tecnico tiene que atender al entrar: solicitudes que le devolvieron,
        /// jovenes nuevos sin dictaminar y bajas de sus jovenes ya confirmadas.
        ///
        /// Dos criterios que no son evidentes:
        ///
        /// Una devuelta deja de contar cuando el tecnico ya levanto otra solicitud para el
        /// mismo joven, que es la forma de atenderla: DEVUELTA es terminal, no se reabre.
        ///
        /// "Alta nueva" es el joven activo que todavia no paso por el dictamen del tecnico,
        /// o sea cuyo estatus no es ACEPTADO ni EXCEPCION, los dos valores que escribe
        /// DictaminarAsignacionTecnico. No se filtra por fecha porque el maestro no guarda
        /// cuando se dio de alta a alguien: dFechaUltimaActualizacion se pisa en cada
        /// reconciliacion.
        ///
        /// Las bajas confirmadas si se acotan a los ultimos 30 dias: el historico completo
        /// es el padron de bajas, aqui solo interesa lo que cambio hace poco.
        /// </summary>
        public async Task<JcfNovedadesTecnicoDTO> ObtenerNovedadesTecnicoAsync(int iCveTecnico)
        {
            var dto = new JcfNovedadesTecnicoDTO();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ObtenerNovedadesTecnico";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var p = cmd.CreateParameter(); p.ParameterName = "@iCveTecnico"; p.Value = iCveTecnico; cmd.Parameters.Add(p);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        dto.iDevueltas = Convert.ToInt32(reader["iDevueltas"]);
                        dto.iAltasNuevas = Convert.ToInt32(reader["iAltasNuevas"]);
                        dto.iBajasConfirmadas = Convert.ToInt32(reader["iBajasConfirmadas"]);
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            dto.devueltas.Add(new JcfDevueltaDTO
                            {
                                iCveSolicitudBaja = Convert.ToInt32(reader["iCveSolicitudBaja"]),
                                iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),
                                cNombreAprendiz = reader["cNombreAprendiz"].ToString(),
                                cMotivoBaja = reader["cMotivoBaja"].ToString(),
                                cNotaEnlace = reader["cNotaEnlace"] == DBNull.Value ? null : reader["cNotaEnlace"].ToString(),
                                dFechaSolicitud = FechaUtc(reader["dFechaSolicitud"])
                            });
                        }
                    }
                }
            }
            conn.Close();
            return dto;
        }

        /// <summary>
        /// Los SP de bajas escriben con SYSUTCDATETIME(), pero el reader no lo sabe y la fecha
        /// salia sin "Z": el navegador la tomaba por local y toda solicitud enviada despues de
        /// las 6 de la tarde aparecia con el dia siguiente. No usarla con dFechaEvento, que es
        /// una fecha capturada a mano y no una hora.
        /// </summary>
        private static DateTime? FechaUtc(object valor)
        {
            return valor == DBNull.Value ? null : DateTime.SpecifyKind(Convert.ToDateTime(valor), DateTimeKind.Utc);
        }

        /// <summary>
        /// Sexo del aprendiz segun la posicion 11 del CURP ("H" o "M"), o null si el CURP
        /// no tiene la forma esperada.
        ///
        /// El parser completo de CURP vive en Redabi.Curp.Validacion.CurpEstructura, pero
        /// referenciar ese proyecto desde la DAL arrastraria sus dependencias de OCR y PDF
        /// (Tesseract, PdfPig, PDFtoImage) para leer un solo caracter. Aqui basta con la
        /// posicion, y cualquier valor distinto de H o M se trata como desconocido.
        /// </summary>
        private static string? SexoDesdeCurp(string? curp)
        {
            var c = curp?.Trim();
            if (string.IsNullOrEmpty(c) || c.Length != 18) return null;
            var sexo = char.ToUpperInvariant(c[10]);
            return sexo == 'H' || sexo == 'M' ? sexo.ToString() : null;
        }

        /// <summary>
        /// Expediente Anexo B de un aprendiz, siempre con los datos derivados que la
        /// pantalla necesita mostrar aunque todavia no exista el expediente.
        ///
        /// Nunca devuelve null cuando el aprendiz existe: si no hay fila en JCF_AnexoB, los
        /// capturables llegan en null y el formulario liga contra eso sin ramas especiales.
        /// La identidad, el contacto y la fecha de inicio salen del maestro, y la sede de la
        /// Comunidad Milpera asignada.
        /// </summary>
        public async Task<JcfAnexoBDTO> ObtenerAnexoBAsync(int aprendizId)
        {
            JcfAnexoBDTO dto;
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ObtenerAnexoB";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCveAprendiz"; p.Value = aprendizId; cmd.Parameters.Add(p);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (!await reader.ReadAsync())
                    {
                        reader.Close();
                        conn.Close();
                        throw new Exception("El aprendiz no existe o esta dado de baja.");
                    }

                    int? Entero(string col) => reader[col] == DBNull.Value ? null : Convert.ToInt32(reader[col]);
                    bool? Booleano(string col) => reader[col] == DBNull.Value ? null : Convert.ToBoolean(reader[col]);
                    string? Texto(string col) => reader[col] == DBNull.Value ? null : reader[col].ToString();
                    DateTime? Fecha(string col) => reader[col] == DBNull.Value ? null : Convert.ToDateTime(reader[col]);

                    // cOtraUniversidad la agrega un script que se aplica aparte del despliegue:
                    // si el back llega primero, el expediente abre sin ella en vez de caerse.
                    bool traeOtraUniversidad = false;
                    for (int i = 0; i < reader.FieldCount; i++)
                        if (reader.GetName(i) == "cOtraUniversidad") { traeOtraUniversidad = true; break; }

                    dto = new JcfAnexoBDTO
                    {
                        iCveAprendiz = Convert.ToInt32(reader["iCveAprendiz"]),

                        iCveEntidadNacimiento   = Entero("iCveEntidadNacimiento"),
                        iCveEntidadResidencia   = Entero("iCveEntidadResidencia"),
                        iCveMunicipioResidencia = Entero("iCveMunicipioResidencia"),
                        cLocalidadResidencia    = Texto("cLocalidadResidencia"),
                        bPuebloIndigena         = Booleano("bPuebloIndigena"),
                        iCvePuebloIndigena      = Entero("iCvePuebloIndigena"),
                        bHablaLenguaIndigena    = Booleano("bHablaLenguaIndigena"),
                        iCveLenguaIndigena      = Entero("iCveLenguaIndigena"),
                        cVarianteLengua         = Texto("cVarianteLengua"),
                        bEsMadreSoltera         = Booleano("bEsMadreSoltera"),
                        iCveGradoAcademico      = Entero("iCveGradoAcademico"),
                        iCveEstatusAcademico    = Entero("iCveEstatusAcademico"),
                        cPerfilCarrera          = Texto("cPerfilCarrera"),
                        iCveEntidadUniversidad  = Entero("iCveEntidadUniversidad"),
                        iCveUniversidad         = Entero("iCveUniversidad"),
                        cOtraUniversidad        = traeOtraUniversidad ? Texto("cOtraUniversidad") : null,

                        cNombre      = Texto("cNombre"),
                        cCURP        = Texto("cCURP"),
                        cSexo        = SexoDesdeCurp(Texto("cCURP")),
                        cTelefono    = Texto("cTelefono"),
                        cCorreo      = Texto("cCorreo"),
                        dFechaInicio = Fecha("dFechaInicio"),

                        iCveComunidad     = Entero("iCveComunidad"),
                        cNombreComunidad  = Texto("cNombreComunidad"),
                        iCveEntidadBase   = Entero("iCveEntidadBase"),
                        iCveMunicipioBase = Entero("iCveMunicipioBase"),
                        cLocalidadBase    = Texto("cLocalidadBase"),

                        dPorcentajeAnexoB         = reader["dPorcentajeAnexoB"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["dPorcentajeAnexoB"]),
                        dFechaRegistro            = Fecha("dFechaRegistro"),
                        dFechaUltimaActualizacion = Fecha("dFechaUltimaActualizacion")
                    };
                }
            }
            conn.Close();
            return dto;
        }

        /// <summary>
        /// Crea o actualiza el expediente Anexo B y devuelve el avance recalculado.
        ///
        /// Del request solo se leen los campos capturables. Identidad, contacto, sede,
        /// porcentaje y fechas se ignoran aunque vengan: viven en el maestro, en la
        /// comunidad asignada, o los pone este mismo metodo.
        ///
        /// Antes de guardar se limpian los campos que no aplican, para que la base diga lo
        /// mismo que la pantalla: sin pueblo indigena no queda clave de pueblo, sin lengua
        /// no queda lengua ni variante, un hombre no queda marcado como madre soltera, y
        /// quien no llego a la universidad no conserva carrera ni universidad.
        /// </summary>
        public async Task<decimal> GuardarAnexoBAsync(JcfAnexoBDTO dto, int iCveUsuario)
        {
            if (dto.iCveAprendiz <= 0)
                throw new Exception("Debe indicar el aprendiz del expediente.");

            // Sexo, regla de universidad, limpieza de lo que no aplica y avance los
            // resuelve el SP: son la misma regla que replica el front y estaban repetidos aqui.
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parametros = new DynamicParameters(new
            {
                dto.iCveAprendiz,
                iCveUsuario,
                dto.iCveEntidadNacimiento,
                dto.iCveEntidadResidencia,
                dto.iCveMunicipioResidencia,
                dto.cLocalidadResidencia,
                dto.bPuebloIndigena,
                dto.iCvePuebloIndigena,
                dto.bHablaLenguaIndigena,
                dto.iCveLenguaIndigena,
                dto.cVarianteLengua,
                dto.bEsMadreSoltera,
                dto.iCveGradoAcademico,
                dto.iCveEstatusAcademico,
                dto.cPerfilCarrera,
                dto.iCveEntidadUniversidad,
                dto.iCveUniversidad
            });
            // Solo viaja con valor: el SP anterior al script de cOtraUniversidad no tiene el
            // parametro y rechazaria hasta los guardados que no lo usan.
            if (!string.IsNullOrWhiteSpace(dto.cOtraUniversidad))
                parametros.Add("cOtraUniversidad", dto.cOtraUniversidad.Trim());
            var pct = await connection.ExecuteScalarAsync<decimal>(
                "jcf.SP_GuardarAnexoB",
                parametros,
                commandType: CommandType.StoredProcedure);
            dto.dPorcentajeAnexoB = pct;
            return pct;
        }

        /// <summary>
        /// Corre la reconciliacion del corte. iCveEstado en null reconcilia nacional.
        ///
        /// El SP declara @iCveEstado INT = NULL y lo usa para dos cosas: filtrar el
        /// snapshot previo y resolver el estado de un joven cuya sucursal no empata con
        /// ninguna entidad del catalogo. En null, ese joven se queda con el estado que ya
        /// tenia. El paso de bajas por ausencia en staging corre nacional en los dos casos.
        ///
        /// Se abrio a null porque la pantalla sacaba la entidad del archivo de planes, y
        /// planes es opcional: sin ese archivo no habia forma de reconciliar aunque
        /// jovenes y tutores ya estuvieran en staging.
        /// </summary>
        public async Task<bool> ReconciliarCortePadronAsync(int iCveUsuario, int? iCveEstado, bool bConfirmarCierre = false, string fechaCorte = null)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "EXEC jcf.sp_reconciliar_corte_padron @iCveUsuario, @iCveEstado, @bConfirmarCierre, @dFechaCorte";
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@iCveUsuario"; p1.Value = iCveUsuario; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@iCveEstado";  p2.Value = iCveEstado.HasValue ? (object)iCveEstado.Value : DBNull.Value;  cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@bConfirmarCierre"; p3.Value = bConfirmarCierre; cmd.Parameters.Add(p3);
                // La fecha del padron al que corresponde el archivo. En null el SP toma la
                // de hoy, que es lo que pasa cuando se reconcilia el mismo dia del corte.
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@dFechaCorte";
                p4.Value = ParsearFechaCorte(fechaCorte) is DateTime corte ? (object)corte : DBNull.Value;
                cmd.Parameters.Add(p4);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> RegistrarCorreccionManualAsync(string curp, int? iCveTutor, int? iCvePlan, int? iCveTecnico, string motivo)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_RegistrarCorreccionManual";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@cCURP"; p1.Value = curp; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@iCveTutor"; p2.Value = (object)iCveTutor ?? DBNull.Value; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@iCvePlan"; p3.Value = (object)iCvePlan ?? DBNull.Value; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@iCveTecnico"; p4.Value = (object)iCveTecnico ?? DBNull.Value; cmd.Parameters.Add(p4);
                var p5 = cmd.CreateParameter(); p5.ParameterName = "@cMotivo"; p5.Value = motivo ?? ""; cmd.Parameters.Add(p5);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> DictaminarAsignacionTecnicoAsync(int iCveAprendiz, bool bAceptado, string motivoRechazo, int iCveUsuario)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_DictaminarAsignacionTecnico";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@bAceptado"; p1.Value = bAceptado; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@cMotivoRechazo"; p2.Value = (object)motivoRechazo ?? DBNull.Value; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@iCveAprendiz"; p3.Value = iCveAprendiz; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@iCveUsuario"; p4.Value = iCveUsuario; cmd.Parameters.Add(p4);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> CrearAprendizManualAsync(JcfCrearAprendizDTO dto)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "EXEC jcf.sp_crear_aprendiz_manual @curp, @nombre, @folio, @tel, @correo, @sucursal, @tutor, @plan, @tecnico, @estado";
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@curp"; p1.Value = dto.cCURP ?? ""; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@nombre"; p2.Value = dto.cNombre ?? ""; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@folio"; p3.Value = (object?)dto.cFolioAprendiz ?? DBNull.Value; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@tel"; p4.Value = (object?)dto.cTelefono ?? DBNull.Value; cmd.Parameters.Add(p4);
                var p5 = cmd.CreateParameter(); p5.ParameterName = "@correo"; p5.Value = (object?)dto.cCorreo ?? DBNull.Value; cmd.Parameters.Add(p5);
                var p6 = cmd.CreateParameter(); p6.ParameterName = "@sucursal"; p6.Value = (object?)dto.cSucursal ?? "Manual"; cmd.Parameters.Add(p6);
                var p7 = cmd.CreateParameter(); p7.ParameterName = "@tutor"; p7.Value = (object?)dto.iCveTutor ?? DBNull.Value; cmd.Parameters.Add(p7);
                var p8 = cmd.CreateParameter(); p8.ParameterName = "@plan"; p8.Value = (object?)dto.iCvePlan ?? DBNull.Value; cmd.Parameters.Add(p8);
                var p9 = cmd.CreateParameter(); p9.ParameterName = "@tecnico"; p9.Value = (object?)dto.iCveTecnico ?? DBNull.Value; cmd.Parameters.Add(p9);
                var p10 = cmd.CreateParameter(); p10.ParameterName = "@estado"; p10.Value = (object?)dto.iCveEstado ?? DBNull.Value; cmd.Parameters.Add(p10);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> ProcesarBajasMasivasAsync(JcfBajaMasivaDTO dto)
        {
            if (dto.cListaCURPs == null || dto.cListaCURPs.Count == 0) return false;
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ProcesarBajasMasivas";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var pl = cmd.CreateParameter(); pl.ParameterName = "@cListaCURPs"; pl.Value = string.Join(",", dto.cListaCURPs); cmd.Parameters.Add(pl);
                var pm = cmd.CreateParameter(); pm.ParameterName = "@cMotivoBaja"; pm.Value = dto.cMotivoBaja ?? "Baja Masiva"; cmd.Parameters.Add(pm);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> RevocarCorreccionManualAsync(string curp)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "EXEC jcf.sp_revocar_correccion_manual @curp";
                var p = cmd.CreateParameter(); p.ParameterName = "@curp"; p.Value = curp; cmd.Parameters.Add(p);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> EliminarTutorAsync(int iCveTutor)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_EliminarTutor";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCveTutor"; p.Value = iCveTutor; cmd.Parameters.Add(p);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> ActualizarTutorAsync(JcfTutorDTO tutor)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            int rowsAffected = 0;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ActualizarTutor";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@cNombre"; p1.Value = (object?)tutor.cNombreCompleto ?? DBNull.Value; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@cCURP"; p2.Value = tutor.cCURP ?? ""; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@iCveTutor"; p3.Value = tutor.iCveTutor; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@cObservaciones"; p4.Value = (object?)tutor.cObservaciones ?? DBNull.Value; cmd.Parameters.Add(p4);
                
                rowsAffected = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            conn.Close();
            return rowsAffected > 0;
        }

        public async Task<bool> EliminarPlanAsync(int iCvePlan)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_EliminarPlan";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCvePlan"; p.Value = iCvePlan; cmd.Parameters.Add(p);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> ActualizarPlanAsync(JcfPlanDTO plan)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ActualizarPlan";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p1 = cmd.CreateParameter(); p1.ParameterName = "@cFolioPlan"; p1.Value = plan.cFolioPlan ?? ""; cmd.Parameters.Add(p1);
                var p2 = cmd.CreateParameter(); p2.ParameterName = "@cNombrePlan"; p2.Value = plan.cNombrePlan ?? ""; cmd.Parameters.Add(p2);
                var p3 = cmd.CreateParameter(); p3.ParameterName = "@cAreaDesarrollo"; p3.Value = plan.cAreaDesarrollo ?? ""; cmd.Parameters.Add(p3);
                var p4 = cmd.CreateParameter(); p4.ParameterName = "@iVacantes"; p4.Value = plan.iVacantes; cmd.Parameters.Add(p4);
                var p5 = cmd.CreateParameter(); p5.ParameterName = "@iCveTutor"; p5.Value = (object?)plan.iCveTutor ?? DBNull.Value; cmd.Parameters.Add(p5);
                var p6 = cmd.CreateParameter(); p6.ParameterName = "@iCvePlan"; p6.Value = plan.iCvePlan; cmd.Parameters.Add(p6);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> EliminarAprendizAsync(int iCveAprendiz, int iCveUsuario)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_EliminarAprendiz";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCveAprendiz"; p.Value = iCveAprendiz; cmd.Parameters.Add(p);
                var pu = cmd.CreateParameter(); pu.ParameterName = "@iCveUsuario"; pu.Value = iCveUsuario; cmd.Parameters.Add(pu);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        /// <summary>
        /// Historial de cortes cerrados, leido de jcf.JCF_Snapshots.
        ///
        /// Antes esto listaba jcf.cargas_hash, que es la bitacora de archivos subidos a
        /// staging: cada Excel aparecia como "snapshot PUBLICADO" en cuanto se cargaba,
        /// antes de reconciliar nada, y las columnas de totales se calculaban con COUNT
        /// sobre las tablas maestras al momento de la consulta, asi que todas las filas
        /// mostraban las cifras de hoy. Un snapshot solo existe cuando
        /// sp_reconciliar_corte_padron corre con @bConfirmarCierre = 1.
        ///
        /// Las cifras y la fecha del corte son las que el procedimiento congelo al
        /// cerrarlo, no un COUNT del momento de la consulta: los cortes anteriores a esas
        /// columnas las devuelven en cero y sin fecha, y asi deben verse.
        ///
        /// El padron de cada corte esta guardado aparte, en jcf.JCF_SnapshotDetalles: una
        /// fila por joven con estatus, tutor, plan y tecnico. Ningun C# la lee todavia.
        /// </summary>
        public async Task<List<JcfCargaDTO>> ListarSnapshotsOficialesAsync()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var filas = await connection.QueryAsync("jcf.SP_ListarSnapshots", commandType: CommandType.StoredProcedure);

            var lista = new List<JcfCargaDTO>();
            foreach (var f in filas)
            {
                bool vigente = (bool)f.bEsVigente;
                lista.Add(new JcfCargaDTO
                {
                    iCveSnapshot             = (int)f.iCveSnapshot,
                    cTipoArchivo             = (string)f.cTipoSnapshot,
                    cEstatus                 = vigente ? "CERRADO_VIGENTE" : "HISTORICO",
                    dFechaRegistro           = (DateTime)f.dFechaSnapshot,
                    dFechaCorte              = (string)f.cFechaCorte,
                    bEsOficialVigente        = vigente,
                    iTotalAprendicesSnapshot = (int)f.iTotalAprendices,
                    iTotalTutoresSnapshot    = (int)f.iTotalTutores,
                    iTotalPlanesSnapshot     = (int)f.iTotalPlanes,
                    // El DTO no tiene campo propio para las bajas del corte; iTotalFilas
                    // esta libre desde que dejo de leerse de la bitacora de cargas.
                    iTotalFilas              = (int)f.iTotalBajas
                });
            }
            return lista;
        }

        public async Task<JcfCargaDTO> ObtenerDetalleSnapshotAsync(int iCveSnapshot)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var f = await connection.QueryFirstOrDefaultAsync(
                "jcf.SP_ObtenerDetalleSnapshot", new { iCveSnapshot }, commandType: CommandType.StoredProcedure);

            if (f == null) return new JcfCargaDTO();

            bool vigente = (bool)f.bEsVigente;
            return new JcfCargaDTO
            {
                iCveSnapshot             = (int)f.iCveSnapshot,
                cTipoArchivo             = (string)f.cTipoSnapshot,
                cEstatus                 = vigente ? "CERRADO_VIGENTE" : "HISTORICO",
                dFechaRegistro           = (DateTime)f.dFechaSnapshot,
                dFechaCorte              = (string)f.cFechaCorte,
                bEsOficialVigente        = vigente,
                iTotalAprendicesSnapshot = (int)f.iTotalAprendices,
                iTotalTutoresSnapshot    = (int)f.iTotalTutores,
                iTotalPlanesSnapshot     = (int)f.iTotalPlanes,
                iTotalFilas              = (int)f.iTotalBajas
            };
        }

        public async Task<bool> LimpiarBorradorStagingAsync()
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_LimpiarBorradorStaging";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        public async Task<bool> EliminarSnapshotAsync(int iCveSnapshot, int iCveUsuario)
        {
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                // Baja logica: el corte y su padron congelado se conservan con quien y
                // cuando lo retiro. Un corte borrado de verdad es evidencia perdida.
                cmd.CommandText = "jcf.SP_EliminarSnapshot";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCveSnapshot"; p.Value = iCveSnapshot; cmd.Parameters.Add(p);
                var pu = cmd.CreateParameter(); pu.ParameterName = "@iCveUsuario"; pu.Value = iCveUsuario; cmd.Parameters.Add(pu);
                await cmd.ExecuteNonQueryAsync();
            }
            conn.Close();
            return true;
        }

        /// <summary>
        /// Restaurar un corte querria decir devolver el padron al estado que tenia en ese
        /// snapshot. jcf.JCF_SnapshotDetalles guarda ese estado -- una fila por joven, con
        /// estatus, tutor, plan y tecnico -- asi que es hacible, pero nadie definio que
        /// pasa con lo ocurrido entre el corte y hoy: bajas dictaminadas, Anexos B
        /// capturados, correcciones manuales. Hasta que eso se acuerde, mejor decir que no
        /// se puede que fingirlo: lo que habia aqui movia la fecha de registro de una carga
        /// y devolvia exito, y quien apretaba el boton creia haber revertido el padron.
        /// </summary>
        public Task<bool> RestaurarSnapshotAsync(int iCveSnapshot)
        {
            throw new NotSupportedException(
                "Restaurar un corte cerrado todavia no esta implementado: el snapshot no guarda el padron.");
        }
        /// <summary>
        /// Asigna al aprendiz la Comunidad Milpera donde hará su servicio, o lo desasigna
        /// si iCveComunidad viene en null.
        ///
        /// La comunidad tiene que ser del mismo técnico que tiene asignado al aprendiz.
        /// Sin esa comprobación cualquiera podría mandar a un aprendiz a la comunidad de
        /// otro: ningún endpoint de JCF deriva la identidad del token, el técnico llega
        /// como parámetro y se le cree.
        /// </summary>
        public async Task<bool> AsignarComunidadAsync(int iCveAprendiz, int? iCveComunidad, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            await connection.ExecuteAsync(
                "jcf.SP_AsignarComunidad",
                new { iCveAprendiz, iCveComunidad, iCveUsuario },
                commandType: CommandType.StoredProcedure);
            return true;
        }

        /// <summary>
        /// Comunidades Milperas activas del técnico, para el selector de "Mis Jóvenes".
        /// </summary>
        public async Task<List<JcfComunidadOpcionDTO>> ListarComunidadesDelTecnicoAsync(int iCveTecnico)
        {
            var list = new List<JcfComunidadOpcionDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ListarComunidadesDelTecnico";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@iCveTecnico"; p.Value = iCveTecnico; cmd.Parameters.Add(p);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfComunidadOpcionDTO
                        {
                            iCveComunidad = Convert.ToInt32(reader["iCveComunidad"]),
                            cNombreComunidad = reader["cNombreComunidad"].ToString(),
                            cClaveComunidad = reader["cClaveComunidad"].ToString(),
                            iCveEntidadFederativa = Convert.ToInt32(reader["iCveEntidadFederativa"]),
                            cDescEntidadFederativa = reader["cDescEntidadFederativa"].ToString(),
                            iCveMunicipio = Convert.ToInt32(reader["iCveMunicipio"]),
                            cLocalidad = reader["cLocalidad"].ToString()
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }
        /// <summary>
        /// Catálogo de grado académico con la marca de nivel superior.
        ///
        /// El catálogo ya se expone en Catalogos/Leer_Lista_REDABI_CatGradoAcademico, pero
        /// ese endpoint pasa por dbo.REDABI_Leer_Lista_CatGradoAcademico, un SP que también
        /// usa el padrón de técnicos y que no está versionado. Se prefiere una lectura
        /// propia de JCF antes que meter mano en algo compartido y ciego.
        /// </summary>
        public async Task<List<JcfGradoAcademicoDTO>> ObtenerCatalogoGradoAcademicoAsync(bool bSoloActivos = true)
        {
            var list = new List<JcfGradoAcademicoDTO>();
            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "jcf.SP_ObtenerCatalogoGradoAcademico";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                var p = cmd.CreateParameter(); p.ParameterName = "@bSoloActivos"; p.Value = bSoloActivos; cmd.Parameters.Add(p);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new JcfGradoAcademicoDTO
                        {
                            iCveGradoAcademico = Convert.ToInt32(reader["iCveGradoAcademico"]),
                            cDescGradoAcademico = reader["cDescGradoAcademico"].ToString(),
                            bRequiereUniversidad = Convert.ToBoolean(reader["bRequiereUniversidad"]),
                            bActivo = Convert.ToBoolean(reader["bActivo"])
                        });
                    }
                }
            }
            conn.Close();
            return list;
        }
    }
}
