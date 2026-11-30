using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using ClosedXML.Excel;

namespace REDABI.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class JcfController : BaseApiController
    {
        private readonly IJcfService _service;

        public JcfController(IJcfService service)
        {
            _service = service;
        }

        /// <summary>
        /// Quién actúa, leído del token y no de la query. Antes usuarioId / iCveUsuario /
        /// iCveTecnico viajaban como parámetro y cualquier sesión podía firmar como otra
        /// persona; lo que las tablas guardaban de auditoría valía lo que valiera ese
        /// parámetro.
        ///
        /// El token trae dos nameidentifier: el handler JWT mapea ahí el sub (el correo) y
        /// queda primero. FindFirstValue tomaba ese, no parseaba y todo se guardaba con 0;
        /// ObtenerIdUsuarioActual se queda con el que sí es entero.
        /// </summary>
        private int UsuarioActual => ObtenerIdUsuarioActual() ?? 0;

        /// <summary>
        /// El técnico ligado al usuario del token, o null si no es técnico (encargada,
        /// enlace, admin). El claim lo emite el login desde el 2026-09-14; un token
        /// anterior no lo trae y en ese caso se respeta el parámetro que mande el front,
        /// que es el comportamiento previo. Ese respaldo desaparece solo al volver a
        /// iniciar sesión, porque la renovación copia los claims que ya había.
        /// </summary>
        private int? TecnicoActual =>
            int.TryParse(User.FindFirstValue("iCveTecnico"), out var id) && id > 0 ? id : null;

        private bool TokenTraeTecnico => User.FindFirst("iCveTecnico") != null;

        /// <summary>
        /// Un técnico solo ve lo suyo aunque mande otro tecnicoId; quien no es técnico
        /// puede filtrar por el que quiera (la encargada revisa a cualquiera).
        /// </summary>
        private int? AcotarTecnico(int? tecnicoId) => TecnicoActual ?? tecnicoId;

        [HttpGet("ListarCargasAnteriores")]
        public async Task<IActionResult> ListarCargasAnteriores()
        {
            return await HandleAsync(() => _service.ListarCargasAnterioresAsync(), "Cargas anteriores obtenidas con éxito");
        }

        [HttpGet("CatalogoEstados")]
        public async Task<IActionResult> CatalogoEstados()
        {
            return await HandleAsync(() => _service.ObtenerCatalogoEstadosAsync(), "Catálogo de estados obtenido");
        }

        [HttpPost("ProcesarCarga")]
        public async Task<IActionResult> ProcesarCarga(
            [FromForm] Microsoft.AspNetCore.Http.IFormFile file,
            [FromForm] string tipo,
            [FromForm] string fechaCorte,
            [FromForm] int iCveEstado)
        {
            return await HandleAsync(async () =>
            {
                if (file == null)
                    throw new Exception("Debe seleccionar un archivo para cargar.");
                if (string.IsNullOrEmpty(tipo))
                    throw new Exception("El tipo de archivo es obligatorio.");
                // Planes REQUIEREN estado específico; jovenes y tutores son nacionales (iCveEstado = 0)
                if (tipo == "planes" && iCveEstado <= 0)
                    throw new Exception("Debe seleccionar el Estado / Entidad Federativa para el archivo de Planes.");

                // ── SEGUNDA BARRERA: Validación de layout Excel en servidor ──
                var layoutError = ValidarLayoutExcel(file, tipo);
                if (layoutError != null)
                    throw new Exception($"LAYOUT_INVALIDO::{System.Text.Json.JsonSerializer.Serialize(layoutError)}");

                // El hash se calcula aquí, sobre el archivo que llegó. Antes lo mandaba el
                // cliente y nunca se recalculaba: dos archivos distintos con el mismo hash
                // declarado pasaban por el mismo, y uno repetido con el hash cambiado se
                // volvía a cargar. Y se pregunta ANTES del bulk loader, que trunca staging
                // y escribe el archivo nuevo: la verificación después dejaba al usuario con
                // un error de duplicado y el staging ya reemplazado.
                string hash;
                using (var stream = file.OpenReadStream())
                    hash = Convert.ToHexString(
                        await System.Security.Cryptography.SHA256.HashDataAsync(stream)).ToLowerInvariant();

                if (await _service.ExisteHashCargaAsync(hash, tipo))
                    throw new Exception("HASH_DUPLICADO");

                // ── CARGA RÁPIDA: SqlBulkCopy via JcfBulkLoader (reemplaza Python ETL) ──
                int? estadoParam = iCveEstado > 0 ? iCveEstado : (int?)null;
                int totalRegistros;
                using (var excelStream = file.OpenReadStream())
                {
                    totalRegistros = await REDABI.BLL.Servicios.JcfBulkLoader.CargarAsync(excelStream, tipo, estadoParam);
                }

                var repoResult = await _service.ProcesarCargaAsync(file.FileName, tipo, hash, totalRegistros, fechaCorte, iCveEstado);
                if (repoResult.cMensaje == "HASH_DUPLICADO")
                    throw new Exception("HASH_DUPLICADO");

                return repoResult;
            }, "Archivo de staging procesado con éxito");
        }

        /// <summary>
        /// Valida el layout del Excel usando ClosedXML (segunda barrera servidor).
        /// Retorna null si el layout es válido, o un JcfLayoutErrorDTO si tiene columnas faltantes.
        /// </summary>
        private JcfLayoutErrorDTO ValidarLayoutExcel(Microsoft.AspNetCore.Http.IFormFile file, string tipo)
        {
            var expected = tipo switch
            {
                "jovenes"  => new List<string> { "No.", "Sucursal", "Folio postulación", "Estatus postulación", "Folio del aprendiz", "Nombre", "Telefono", "CURP", "Correo", "Fecha de inicio", "Nombre del tutor", "Nombre del plan" },
                "tutores"  => new List<string> { "No.", "Folio", "Estatus Tutor", "Nombre", "CURP", "Numeros de contacto", "Correo electrónico" },
                "planes"   => new List<string> { "No.", "Folio de plan", "Nombre", "Estatus", "Área de desarrollo", "Días", "Horario", "Número de vacantes", "Folio tutor", "Tutor" },
                _          => new List<string>()
            };
            if (!expected.Any()) return null;

            try
            {
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var ws = workbook.Worksheet(1);

                // Intentar fila 1 primero, si tiene < 4 columnas usar fila 2
                var row1 = ws.Row(1).CellsUsed().Select(c => c.GetString().Trim()).ToList();
                var row2 = ws.Row(2).CellsUsed().Select(c => c.GetString().Trim()).ToList();
                var headers = row1.Count >= expected.Count / 2 ? row1 : row2;

                string Normalize(string s) => System.Text.RegularExpressions.Regex.Replace(
                    s.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD), @"[\u0300-\u036f]", "");

                var normalizedHeaders = headers.Select(Normalize).ToList();
                var faltantes = expected.Where(e => !normalizedHeaders.Any(h => h.Contains(Normalize(e)))).ToList();

                if (faltantes.Any())
                    return new JcfLayoutErrorDTO
                    {
                        cNombreArchivo       = file.FileName,
                        cTipoArchivo         = tipo,
                        cColumnasEsperadas   = expected,
                        cColumnasEncontradas = headers,
                        cColumnasFaltantes   = faltantes
                    };
            }
            catch { /* Si no es un Excel válido, el error de Python lo capturará */ }
            return null;
        }

        [HttpGet("ListarExcepciones")]
        public async Task<IActionResult> ListarExcepciones()
        {
            return await HandleAsync(() => _service.ListarExcepcionesAsync(), "Excepciones obtenidas con éxito");
        }

        [HttpPut("ResolverExcepcion")]
        public async Task<IActionResult> ResolverExcepcion(int id, bool aprobada)
        {
            return await HandleAsync(() => _service.ResolverExcepcionAsync(id, aprobada), "Excepción resuelta");
        }

        [HttpGet("TableroNacional")]
        public async Task<IActionResult> TableroNacional([FromQuery] int? iCveEstado = null, [FromQuery] int? iCveMunicipio = null)
        {
            return await HandleAsync(() => _service.ObtenerTableroNacionalAsync(iCveEstado, iCveMunicipio), "Tablero Nacional obtenido con éxito");
        }

        [HttpGet("AnexoB/{aprendizId}")]
        public async Task<IActionResult> ObtenerAnexoB(int aprendizId)
        {
            return await HandleAsync(() => _service.ObtenerAnexoBAsync(aprendizId), "Anexo B obtenido con éxito");
        }

        [HttpPost("GuardarAnexoB")]
        public async Task<IActionResult> GuardarAnexoB([FromBody] JcfAnexoBDTO dto)
        {
            return await HandleAsync(() => _service.GuardarAnexoBAsync(dto, UsuarioActual), "Anexo B guardado con éxito");
        }

        [HttpGet("TableroEnlace")]
        public async Task<IActionResult> TableroEnlace(int entidadId = 1)
        {
            return await HandleAsync(() => _service.ObtenerTableroEnlaceAsync(entidadId), "Tablero Enlace obtenido con éxito");
        }

        [HttpGet("PadronTutores")]
        public async Task<IActionResult> PadronTutores(int? tecnicoId = null)
        {
            return await HandleAsync(() => _service.ListarPadronTutoresAsync(AcotarTecnico(tecnicoId)), "Padrón de Tutores obtenido con éxito");
        }

        [HttpGet("PadronTecnico")]
        public async Task<IActionResult> PadronTecnico(int? tecnicoId = null)
        {
            return await HandleAsync(() => _service.ListarPadronTecnicoAsync(AcotarTecnico(tecnicoId) ?? 0), "Padrón Técnico obtenido con éxito");
        }

        /// <summary>
        /// Solo para la encargada: cuanto separa la localidad de residencia de cada
        /// joven (Anexo B) de su Comunidad Milpera asignada. A diferencia del resto de
        /// JCF, este endpoint SI corta con 403 antes de HandleAsync — el dato es de
        /// decision operativa, no de consulta general del piloto.
        /// </summary>
        [Authorize(Roles = "JCF_EncargadaApB")]
        [HttpGet("DistanciaResidencia")]
        public async Task<IActionResult> DistanciaResidencia()
        {
            return await HandleAsync(() => _service.ListarDistanciaResidenciaAsync(), "Distancia residencia-sede obtenida con éxito");
        }

        /// <summary>
        /// Multipart y no JSON: la solicitud puede traer el PDF de evidencia, obligatorio si el
        /// motivo tiene bRequiereEvidencia (lo decide jcf.SP_SolicitarBaja).
        /// </summary>
        [HttpPost("SolicitarBaja")]
        public async Task<IActionResult> SolicitarBaja([FromForm] JcfSolicitudBajaDTO dto, Microsoft.AspNetCore.Http.IFormFile? evidencia)
        {
            if (TokenTraeTecnico) dto.iCveTecnico = TecnicoActual ?? 0;
            return await HandleAsync(() => _service.SolicitarBajaAsync(dto, evidencia), "Solicitud de baja registrada");
        }

        /// <summary>
        /// Verifica, devuelve o tramita una solicitud de baja. El dictamen viaja en el
        /// cuerpo y no en la query porque la nota es texto libre del usuario: un & o un #
        /// cortaba el parámetro.
        /// </summary>
        [HttpPut("DictaminarBaja")]
        public async Task<IActionResult> DictaminarBaja([FromBody] JcfDictamenBajaDTO dto)
        {
            dto.iCveUsuario = UsuarioActual;
            return await HandleAsync(() => _service.DictaminarBajaAsync(dto), "Solicitud dictaminada con éxito");
        }

        [HttpGet("CatalogoMotivoBaja")]
        public async Task<IActionResult> CatalogoMotivoBaja(bool soloActivos = true)
        {
            return await HandleAsync(() => _service.ObtenerCatalogoMotivoBajaAsync(soloActivos), "Catálogo de motivos de baja obtenido con éxito");
        }

        /// <summary>
        /// Catalogo de motivos editable solo por la encargada: decide que bajas exigen
        /// evidencia. Corta con 403 antes de HandleAsync, como DistanciaResidencia.
        /// </summary>
        [Authorize(Roles = "JCF_EncargadaApB")]
        [HttpPost("CrearMotivoBaja")]
        public async Task<IActionResult> CrearMotivoBaja([FromBody] JcfMotivoBajaDTO dto)
        {
            return await HandleAsync(() => _service.GuardarMotivoBajaAsync(null, dto), "Motivo de baja creado con éxito");
        }

        /// <summary>Quitar un motivo es bActivo = false; nunca se borra.</summary>
        [Authorize(Roles = "JCF_EncargadaApB")]
        [HttpPut("EditarMotivoBaja/{id:int}")]
        public async Task<IActionResult> EditarMotivoBaja(int id, [FromBody] JcfMotivoBajaDTO dto)
        {
            return await HandleAsync(() => _service.GuardarMotivoBajaAsync(id, dto), "Motivo de baja actualizado con éxito");
        }

        [HttpGet("PadronPlanes")]
        public async Task<IActionResult> PadronPlanes()
        {
            return await HandleAsync(() => _service.ListarPadronPlanesAsync(), "Padrón de Planes obtenido con éxito");
        }

        [HttpPost("CrearTutor")]
        public async Task<IActionResult> CrearTutor([FromBody] JcfTutorDTO tutor)
        {
            return await HandleAsync(() => _service.CrearTutorAsync(tutor), "Tutor creado con éxito");
        }

        [HttpPost("CrearPlan")]
        public async Task<IActionResult> CrearPlan([FromBody] JcfPlanDTO plan)
        {
            return await HandleAsync(() => _service.CrearPlanAsync(plan), "Plan creado con éxito");
        }

        /// <summary>
        /// Reconcilia el corte. Sin iCveEstado (o con 0) corre nacional, que es lo que
        /// hace falta cuando el borrador trae jóvenes y tutores pero no planes: los dos
        /// archivos nacionales no traen entidad y el SP acepta @iCveEstado NULL.
        ///
        /// fechaCorte es la fecha del padrón que se está cerrando, no la del día: se
        /// guarda con el snapshot cuando confirmarCierre viene en true. Formato ISO
        /// (yyyy-MM-dd); lo que no se entienda queda nulo y el SP usa la de hoy.
        /// </summary>
        [HttpPost("ReconciliarCortePadron")]
        public async Task<IActionResult> ReconciliarCortePadron(int? iCveEstado = null, bool confirmarCierre = false, string fechaCorte = null)
        {
            int? entidad = iCveEstado > 0 ? iCveEstado : null;
            return await HandleAsync(() => _service.ReconciliarCortePadronAsync(UsuarioActual, entidad, confirmarCierre, fechaCorte), "Reconciliación de corte de padrón completada con éxito");
        }

        [HttpPost("RegistrarCorreccionManual")]
        public async Task<IActionResult> RegistrarCorreccionManual(string curp, int? tutorId, int? planId, int? tecnicoId, string motivo)
        {
            return await HandleAsync(() => _service.RegistrarCorreccionManualAsync(curp, tutorId, planId, tecnicoId, motivo), "Corrección manual registrada y aplicada con éxito");
        }

        [HttpPut("DictaminarAsignacionTecnico")]
        public async Task<IActionResult> DictaminarAsignacionTecnico(int aprendizId, bool aceptado, string? motivoRechazo = null)
        {
            return await HandleAsync(() => _service.DictaminarAsignacionTecnicoAsync(aprendizId, aceptado, motivoRechazo, UsuarioActual), "Asignación de aprendiz dictaminada por técnico con éxito");
        }

        [HttpPost("CrearAprendizManual")]
        public async Task<IActionResult> CrearAprendizManual([FromBody] JcfCrearAprendizDTO dto)
        {
            return await HandleAsync(() => _service.CrearAprendizManualAsync(dto), "Aprendiz registrado manualmente con éxito");
        }

        [HttpPost("ProcesarBajasMasivas")]
        public async Task<IActionResult> ProcesarBajasMasivas([FromBody] JcfBajaMasivaDTO dto)
        {
            return await HandleAsync(() => _service.ProcesarBajasMasivasAsync(dto), "Bajas masivas procesadas con éxito");
        }

        [HttpPost("RevocarCorreccionManual")]
        public async Task<IActionResult> RevocarCorreccionManual(string curp)
        {
            return await HandleAsync(() => _service.RevocarCorreccionManualAsync(curp), "Memoria de corrección manual revocada con éxito");
        }

        /// <summary>
        /// Cola de solicitudes. Sin filtros devuelve el país entero, que es lo que ve la
        /// encargada; el enlace estatal debe mandar su estadoId y el técnico su tecnicoId.
        /// </summary>
        [HttpGet("ListarSolicitudesBaja")]
        public async Task<IActionResult> ListarSolicitudesBaja([FromQuery] int? tecnicoId = null, [FromQuery] int? estadoId = null, [FromQuery] string? estatus = null)
        {
            return await HandleAsync(() => _service.ListarSolicitudesBajaAsync(AcotarTecnico(tecnicoId), estadoId, estatus), "Solicitudes de baja obtenidas con éxito");
        }

        /// <summary>
        /// Padrón de bajas ya confirmadas. El alcance lo da quien consulta: el técnico
        /// manda su tecnicoId, el enlace su estadoId, la encargada ninguno de los dos.
        /// </summary>
        [HttpGet("PadronBajas")]
        public async Task<IActionResult> PadronBajas([FromQuery] int? estadoId = null, [FromQuery] int? tecnicoId = null, [FromQuery] DateTime? desde = null, [FromQuery] DateTime? hasta = null)
        {
            return await HandleAsync(() => _service.ListarPadronBajasAsync(estadoId, AcotarTecnico(tecnicoId), desde, hasta), "Padrón de bajas obtenido con éxito");
        }

        /// <summary>
        /// Pendientes del técnico: solicitudes que le devolvieron, jóvenes nuevos sin
        /// dictaminar y bajas de sus jóvenes confirmadas en los últimos 30 días.
        /// </summary>
        [HttpGet("NovedadesTecnico")]
        public async Task<IActionResult> NovedadesTecnico([FromQuery] int tecnicoId)
        {
            return await HandleAsync(() => _service.ObtenerNovedadesTecnicoAsync(TecnicoActual ?? tecnicoId), "Novedades del técnico obtenidas con éxito");
        }

        [HttpDelete("EliminarTutor/{id:int}")]
        public async Task<IActionResult> EliminarTutor(int id)
        {
            return await HandleAsync(() => _service.EliminarTutorAsync(id), "Tutor dado de baja con éxito");
        }

        [HttpPut("ActualizarTutor")]
        public async Task<IActionResult> ActualizarTutor([FromBody] JcfTutorDTO dto)
        {
            return await HandleAsync(() => _service.ActualizarTutorAsync(dto), "Tutor actualizado con éxito");
        }

        [HttpDelete("EliminarPlan/{id:int}")]
        public async Task<IActionResult> EliminarPlan(int id)
        {
            return await HandleAsync(() => _service.EliminarPlanAsync(id), "Plan eliminado con éxito");
        }

        [HttpPut("ActualizarPlan")]
        public async Task<IActionResult> ActualizarPlan([FromBody] JcfPlanDTO dto)
        {
            return await HandleAsync(() => _service.ActualizarPlanAsync(dto), "Plan actualizado con éxito");
        }

        [HttpDelete("EliminarAprendiz/{id:int}")]
        public async Task<IActionResult> EliminarAprendiz(int id)
        {
            return await HandleAsync(() => _service.EliminarAprendizAsync(id, UsuarioActual), "Aprendiz dado de baja con éxito");
        }

        [HttpGet("SnapshotsOficiales")]
        public async Task<IActionResult> SnapshotsOficiales()
        {
            return await HandleAsync(() => _service.ListarSnapshotsOficialesAsync(), "Histórico de snapshots oficiales obtenido con éxito");
        }

        [HttpGet("DetalleSnapshot/{id}")]
        public async Task<IActionResult> DetalleSnapshot(int id)
        {
            return await HandleAsync(() => _service.ObtenerDetalleSnapshotAsync(id), "Detalle del snapshot oficial obtenido con éxito");
        }

        [HttpPost("LimpiarBorradorStaging")]
        public async Task<IActionResult> LimpiarBorradorStaging()
        {
            return await HandleAsync(() => _service.LimpiarBorradorStagingAsync(), "Borrador de staging descartado y datos limpiados con éxito");
        }

        [HttpDelete("EliminarSnapshot/{id:int}")]
        public async Task<IActionResult> EliminarSnapshot(int id)
        {
            return await HandleAsync(() => _service.EliminarSnapshotAsync(id, UsuarioActual), "Snapshot eliminado con éxito");
        }

        [HttpPost("RestaurarSnapshot")]
        public async Task<IActionResult> RestaurarSnapshot(int id)
        {
            return await HandleAsync(() => _service.RestaurarSnapshotAsync(id), "Snapshot restaurado como oficial vigente con éxito");
        }

        [HttpPut("AsignarComunidad")]
        public async Task<IActionResult> AsignarComunidad(int aprendizId, int? iCveComunidad = null)
        {
            return await HandleAsync(() => _service.AsignarComunidadAsync(aprendizId, iCveComunidad, UsuarioActual), "Comunidad asignada al aprendiz con éxito");
        }

        [HttpGet("ComunidadesDelTecnico")]
        public async Task<IActionResult> ComunidadesDelTecnico([FromQuery] int tecnicoId)
        {
            return await HandleAsync(() => _service.ListarComunidadesDelTecnicoAsync(TecnicoActual ?? tecnicoId), "Comunidades del técnico obtenidas con éxito");
        }
        [HttpGet("CatalogoGradoAcademico")]
        public async Task<IActionResult> CatalogoGradoAcademico(bool soloActivos = true)
        {
            return await HandleAsync(() => _service.ObtenerCatalogoGradoAcademicoAsync(soloActivos), "Catálogo de grado académico obtenido con éxito");
        }
    }
}
