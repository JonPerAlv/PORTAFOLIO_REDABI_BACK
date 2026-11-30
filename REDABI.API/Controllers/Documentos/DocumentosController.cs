using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model.DTO;
using REDABI.Utility;
using System;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Documentos
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DocumentosController : BaseApiController
    {
        private readonly IDocumentosService _documentosService;
        private readonly IComunidadesService _comunidadesService;
        private readonly IProductorRepository _productorRepository;
        private readonly IRevisionService _revisionService;

        public DocumentosController(
            IDocumentosService documentosService,
            IComunidadesService comunidadesService,
            IProductorRepository productorRepository,
            IRevisionService revisionService)
        {
            _revisionService = revisionService;
            _documentosService = documentosService;
            _comunidadesService = comunidadesService;
            _productorRepository = productorRepository;
        }

        [HttpGet]
        [Route("ListarTiposDocumento")]
        public async Task<IActionResult> ListarTiposDocumento()
        {
            return await HandleAsync(async () => await _documentosService.ListarTiposDocumento(), "ListarTiposDocumento Exitoso");
        }

        [HttpGet]
        [Route("ListarDocumentosProductor/{iCveProductor}")]
        public async Task<IActionResult> ListarDocumentosProductor(int iCveProductor)
        {
            return await HandleAsync(async () => await _documentosService.ListarDocumentosProductor(iCveProductor), "ListarDocumentosProductor Exitoso");
        }

        [HttpPost]
        [Route("SubirDocumento")]
        public async Task<IActionResult> SubirDocumento(
            [FromForm] IFormFile file,
            [FromForm] int iCveProductor,
            [FromForm] string curp,
            [FromForm] int iCveTipoDocumento,
            [FromForm] int iCveUsuarioRegistro)
        {
            var rol = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rol == "20" || rol == "12" || rol == "13" || rol == "2")
                return StatusCode(403, new { status = false, msg = "Este rol es de solo consulta y no tiene permisos de escritura." });

            return await HandleAsync(async () =>
            {
                int usuarioRegistro = ObtenerIdUsuarioActual() ?? iCveUsuarioRegistro;
                return await _documentosService.SubirDocumentoProductor(file, iCveProductor, curp, iCveTipoDocumento, usuarioRegistro);
            }, "SubirDocumento Exitoso");
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("DescargarDocumento/{fileId}/{fileName}")]
        public async Task<IActionResult> DescargarDocumento(string fileId, string fileName)
        {
            try
            {
                var stream = await _documentosService.DescargarDocumento(fileId);
                Response.Headers.Append("Content-Disposition", $"inline; filename=\"{fileName}\"");
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpDelete]
        [Route("EliminarDocumento/{iCveProductorDocumento}/{fileId}")]
        public async Task<IActionResult> EliminarDocumento(int iCveProductorDocumento, string fileId)
        {
            var rol = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rol == "20" || rol == "12" || rol == "13" || rol == "2")
                return StatusCode(403, new { status = false, msg = "Este rol es de solo consulta y no tiene permisos de eliminación." });

            return await HandleAsync<bool>(async () =>
            {
                return await _documentosService.EliminarDocumentoProductor(iCveProductorDocumento, fileId);
            }, "EliminarDocumento Exitoso");
        }

        [HttpGet]
        [Route("DescargarZipProductor/{iCveProductor}")]
        public async Task<IActionResult> DescargarZipProductor(int iCveProductor)
        {
            try
            {
                var (entidadFiltro, _, esNC) = ResolverAmbitoTerritorial();
                var (zipBytes, curp) = await _documentosService.DescargarZipProductor(iCveProductor, entidadFiltro, esNC);
                await RegistrarZipProductor(iCveProductor);
                return File(zipBytes, "application/zip", $"REDABI_DOC_{curp}.zip");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        /// <summary>
        /// Deja en la bitácora de consulta quién bajó el expediente de un productor. Si el registro
        /// falla (p. ej. el script 52 aún no se aplica), el ZIP sale igual: es auditoría, no un requisito.
        /// </summary>
        private async Task RegistrarZipProductor(int iCveProductor)
        {
            var idUsuario = ObtenerIdUsuarioLogueado();
            if (idUsuario == null) return;
            int? idRol = int.TryParse(User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value, out var r) ? r : null;
            try
            {
                await _revisionService.RegistrarConsultaDocumento(idUsuario.Value, idRol,
                    new REDABI_RevisionConsultaDocumentoDTO { cAccion = "ZIP_PRODUCTOR", cObjeto = "PRODUCTOR_DOC", iCveObjeto = iCveProductor },
                    HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers["User-Agent"].ToString());
            }
            catch (Exception ex)
            {
                LoggerService.RegistrarError(ex, "Documentos/RegistrarZipProductor");
            }
        }

        [HttpGet]
        [Route("ListarTiposDocumentoComunidad")]
        public async Task<IActionResult> ListarTiposDocumentoComunidad()
        {
            return await HandleAsync(async () => await _documentosService.ListarTiposDocumentoComunidad(), "ListarTiposDocumentoComunidad Exitoso");
        }

        [HttpGet]
        [Route("ListarDocumentosComunidad/{iCveComunidad}")]
        public async Task<IActionResult> ListarDocumentosComunidad(int iCveComunidad)
        {
            return await HandleAsync(async () => await _documentosService.ListarDocumentosComunidad(iCveComunidad), "ListarDocumentosComunidad Exitoso");
        }

        [HttpPost]
        [Route("SubirDocumentoComunidad")]
        public async Task<IActionResult> SubirDocumentoComunidad(
            [FromForm] IFormFile file,
            [FromForm] int iCveComunidad,
            [FromForm] string claveComunidad,
            [FromForm] int iCveTipoDocumentoComunidad,
            [FromForm] int iCveUsuarioRegistro)
        {
            var rol = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rol == "20" || rol == "12" || rol == "13" || rol == "2")
                return StatusCode(403, new { status = false, msg = "Este rol es de solo consulta y no tiene permisos de escritura." });

            return await HandleAsync(async () =>
            {
                int usuarioRegistro = ObtenerIdUsuarioActual() ?? iCveUsuarioRegistro;
                return await _documentosService.SubirDocumentoComunidad(file, iCveComunidad, claveComunidad, iCveTipoDocumentoComunidad, usuarioRegistro);
            }, "SubirDocumentoComunidad Exitoso");
        }

        [HttpDelete]
        [Route("EliminarDocumentoComunidad/{iCveComunidadDocumento}/{fileId}")]
        public async Task<IActionResult> EliminarDocumentoComunidad(int iCveComunidadDocumento, string fileId)
        {
            var rol = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rol == "20" || rol == "12" || rol == "13" || rol == "2")
                return StatusCode(403, new { status = false, msg = "Este rol es de solo consulta y no tiene permisos de eliminación." });

            return await HandleAsync<bool>(async () =>
            {
                return await _documentosService.EliminarDocumentoComunidad(iCveComunidadDocumento, fileId);
            }, "EliminarDocumentoComunidad Exitoso");
        }

        [HttpGet]
        [Route("DescargarZipComunidad/{iCveComunidad}")]
        public async Task<IActionResult> DescargarZipComunidad(int iCveComunidad)
        {
            try
            {
                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                var (zipBytes, clave) = await _documentosService.DescargarZipComunidad(iCveComunidad, entidadFiltro, tecnicoFiltro, esNC);
                return File(zipBytes, "application/zip", $"REDABI_DOC_{clave}.zip");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpGet]
        [Route("ObtenerRastreoDocumental")]
        public async Task<IActionResult> ObtenerRastreoDocumental([FromQuery] int? iCveTecnico, [FromQuery] int? iCveEntidadFederativa, [FromQuery] int? iCveComunidad, [FromQuery] int? iCveZona)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
            var usuario = User.Identity?.Name ?? "";
            bool esPruebaOAdmin = esNC || usuario.StartsWith("PRUEBA_", StringComparison.OrdinalIgnoreCase);

            if (!esPruebaOAdmin)
            {
                if (entidadFiltro == 1 || entidadFiltro == 2)
                    entidadFiltro = -1;
                if (tecnicoFiltro == 920 || tecnicoFiltro == 921)
                    tecnicoFiltro = -1;
            }

            return await HandleAsync(async () => await _documentosService.ObtenerRastreoDocumental(tecnicoFiltro, entidadFiltro, iCveComunidad, iCveZona), "ObtenerRastreoDocumental Exitoso");
        }

        [HttpGet]
        [Route("ZonasEstado")]
        public async Task<IActionResult> ZonasEstado([FromQuery] int? iCveEntidadFederativa = null)
        {
            var (entidadFiltro, _, _) = ResolverAmbitoTerritorial(iCveEntidadFederativa);
            return await HandleAsync(async () => await _documentosService.ListarZonasEstado(entidadFiltro), "Zonas del estado obtenidas exitosamente");
        }

        [HttpGet]
        [Route("DescargarZipRastreo")]
        public async Task<IActionResult> DescargarZipRastreo([FromQuery] int? iCveTecnico, [FromQuery] int? iCveEntidadFederativa, [FromQuery] int? iCveComunidad, [FromQuery] int? iCveZona)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
            var usuario = User.Identity?.Name ?? "";
            bool esPruebaOAdmin = esNC || usuario.StartsWith("PRUEBA_", StringComparison.OrdinalIgnoreCase);

            if (!esPruebaOAdmin)
            {
                if (entidadFiltro == 1 || entidadFiltro == 2)
                    entidadFiltro = -1;
                if (tecnicoFiltro == 920 || tecnicoFiltro == 921)
                    tecnicoFiltro = -1;
            }

            try
            {
                byte[] zipBytes = await _documentosService.DescargarZipRastreo(tecnicoFiltro, entidadFiltro, iCveComunidad, iCveZona);
                return File(zipBytes, "application/zip", $"Rastreo_Documental_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpPut]
        [Route("ValidarDocumentoProductor")]
        public async Task<IActionResult> ValidarDocumentoProductor([FromBody] ValidarDocumentoDTO model)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? model.IdUsuario;
            var (_, _, esNC) = ResolverAmbitoTerritorial();

            if (string.Equals(model.cTipoValidacion, "NC", StringComparison.OrdinalIgnoreCase))
            {
                if (!esNC)
                    return StatusCode(403, new { status = false, msg = "Solo los roles de Nivel Central pueden realizar validaciones de tipo NC." });
            }
            else if (string.Equals(model.cTipoValidacion, "EE", StringComparison.OrdinalIgnoreCase))
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                if (!esNC && rolClaim != RolesSistema.N23Estatal)
                    return StatusCode(403, new { status = false, msg = "Solo el Enlace Estatal o Nivel Central pueden realizar validaciones de tipo EE." });
            }

            return await HandleAsync(async () => await _documentosService.ValidarDocumentoProductor(model, idUsuario), "Estatus de validación actualizado con éxito");
        }

        [HttpPut]
        [Route("ValidarDocumentoComunidad")]
        public async Task<IActionResult> ValidarDocumentoComunidad([FromBody] ValidarDocumentoDTO model)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? model.IdUsuario;
            var (_, _, esNC) = ResolverAmbitoTerritorial();

            if (string.Equals(model.cTipoValidacion, "NC", StringComparison.OrdinalIgnoreCase))
            {
                if (!esNC)
                    return StatusCode(403, new { status = false, msg = "Solo los roles de Nivel Central pueden realizar validaciones de tipo NC." });
            }
            else if (string.Equals(model.cTipoValidacion, "EE", StringComparison.OrdinalIgnoreCase))
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                if (!esNC && rolClaim != RolesSistema.N23Estatal)
                    return StatusCode(403, new { status = false, msg = "Solo el Enlace Estatal o Nivel Central pueden realizar validaciones de tipo EE." });
            }

            return await HandleAsync(async () => await _documentosService.ValidarDocumentoComunidad(model, idUsuario), "Estatus de validación actualizado con éxito");
        }

        [HttpGet]
        [Route("ListarConfiguracionesDrive")]
        public async Task<IActionResult> ListarConfiguracionesDrive()
        {
            return await HandleAsync(async () => await _documentosService.ListarConfiguracionesDrive(), "ListarConfiguracionesDrive Exitoso");
        }

        [HttpPost]
        [Route("ActivarNuevaConfiguracionDrive")]
        public async Task<IActionResult> ActivarNuevaConfiguracionDrive([FromBody] NuevaConfiguracionDriveDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.cNombreUnidad) ||
                string.IsNullOrWhiteSpace(model.cFolderIdProductor) ||
                string.IsNullOrWhiteSpace(model.cFolderIdComunidad))
            {
                throw new Exception("El nombre de la unidad y los IDs de carpeta de Productores y Comunidades son obligatorios.");
            }

            return await HandleAsync(async () => await _documentosService.ActivarNuevaConfiguracionDrive(model), "Nueva unidad compartida activada exitosamente");
        }

        [HttpPost]
        [Route("UpsertConfiguracionDrive")]
        public async Task<IActionResult> UpsertConfiguracionDrive([FromBody] ConfiguracionDriveDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.cNombreUnidad) ||
                string.IsNullOrWhiteSpace(model.cFolderIdProductor) ||
                string.IsNullOrWhiteSpace(model.cFolderIdComunidad))
            {
                throw new Exception("El nombre de la unidad y los IDs de carpeta de Productores y Comunidades son obligatorios.");
            }

            return await HandleAsync(async () => await _documentosService.UpsertConfiguracionDrive(model), "Configuración de Google Drive guardada exitosamente");
        }

        [HttpPut]
        [Route("MarcarComunidadCompleto/{iCveComunidad:int}/{bCompleto:bool}")]
        public async Task<IActionResult> MarcarComunidadCompleto(int iCveComunidad, bool bCompleto)
        {
            return await HandleAsync(async () =>
            {
                await ValidarPuedeMarcarCompleta(iCveComunidad);
                return await _documentosService.MarcarComunidadCompleto(iCveComunidad, bCompleto);
            }, "Documentos/MarcarComunidadCompleto Exitoso");
        }

        [HttpPost]
        [Route("MarcarComunidadCompleto")]
        public async Task<IActionResult> MarcarComunidadCompletoAnterior([FromQuery] int iCveComunidad, [FromQuery] int bCompleto)
        {
            return await HandleAsync(async () =>
            {
                await ValidarPuedeMarcarCompleta(iCveComunidad);
                return await _documentosService.MarcarComunidadCompleto(iCveComunidad, bCompleto == 1);
            }, "Documentos/MarcarComunidadCompleto Exitoso");
        }

        private async Task ValidarPuedeMarcarCompleta(int iCveComunidad)
        {
            var rol = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rol == RolesSistema.Tecnico || rol == "20" || rol == "12" || rol == "13" || rol == "2")
                throw new UnauthorizedAccessException("Este rol no tiene permisos para marcar o desbloquear una comunidad como completa.");
            if (rol == RolesSistema.OficinasCentrales)
                throw new UnauthorizedAccessException("Oficinas Centrales es un rol de solo consulta.");

            var comunidad = await _comunidadesService.Detalle(iCveComunidad)
                ?? throw new System.Collections.Generic.KeyNotFoundException("Comunidad no encontrada.");
            var (entidad, _, esNC) = ResolverAmbitoTerritorial();
            if (!esNC && entidad.HasValue && entidad.Value > 0 && comunidad.iCveEntidadFederativa != entidad.Value)
                throw new UnauthorizedAccessException("Acceso denegado: la comunidad es de otro estado.");
        }

        [HttpGet]
        [Route("CartaSembrandoVida/{iCveProductor:int}")]
        public async Task<IActionResult> ObtenerCartaSembrandoVida(int iCveProductor)
        {
            return await HandleAsync(async () =>
            {
                return await _documentosService.ObtenerCartaSembrandoVida(iCveProductor);
            }, "Consulta de carta Sembrando Vida exitosa");
        }

        [HttpPost]
        [Route("SubirCartaSembrandoVida")]
        public async Task<IActionResult> SubirCartaSembrandoVida([FromForm] IFormFile file, [FromForm] int iCveProductor)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede subir la carta de Sembrando Vida.");

                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                var productor = await _productorRepository.ObtenerPorId(iCveProductor);
                if (productor == null)
                    throw new KeyNotFoundException("Productor no encontrado.");

                var comunidad = await _comunidadesService.Detalle(productor.iCveComunidad);
                if (tecnicoFiltro.HasValue && tecnicoFiltro.Value > 0 && comunidad != null && comunidad.iCveTecnico != tecnicoFiltro.Value)
                    throw new UnauthorizedAccessException("El productor no pertenece a sus comunidades asignadas.");

                int idUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                return await _documentosService.SubirCartaSembrandoVida(file, iCveProductor, idUsuario);
            }, "Carta de Sembrando Vida subida exitosamente");
        }

        [HttpDelete]
        [Route("EliminarCartaSembrandoVida/{iCveCartaFirmada:int}")]
        public async Task<IActionResult> EliminarCartaSembrandoVida(int iCveCartaFirmada)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede eliminar la carta de Sembrando Vida.");

                int idUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                return await _documentosService.EliminarCartaSembrandoVida(iCveCartaFirmada, idUsuario);
            }, "Carta de Sembrando Vida eliminada exitosamente");
        }

        private async Task ValidarAccesoTerritorialComunidad(int iCveComunidad)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
            var comunidad = await _comunidadesService.Detalle(iCveComunidad)
                ?? throw new KeyNotFoundException("Comunidad no encontrada.");

            if (esNC) return;

            if (tecnicoFiltro.HasValue && tecnicoFiltro.Value > 0)
            {
                if (comunidad.iCveTecnico != tecnicoFiltro.Value)
                    throw new UnauthorizedAccessException("Acceso denegado: No cuenta con autorización para consultar o gestionar comunidades de otro técnico.");
                return;
            }

            if (entidadFiltro.HasValue && entidadFiltro.Value > 0)
            {
                if (comunidad.iCveEntidadFederativa != entidadFiltro.Value)
                    throw new UnauthorizedAccessException("Acceso denegado: La comunidad pertenece a otra entidad federativa fuera de su demarcación asignada.");
                return;
            }

            throw new UnauthorizedAccessException("Acceso denegado: Usuario sin demarcación territorial asignada.");
        }

        private async Task ValidarTecnicoPropietarioComunidad(int iCveComunidad)
        {
            var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (rolClaim != "1")
                throw new UnauthorizedAccessException("Solo el técnico puede subir los formatos de suspensión de Sembrando Vida.");

            var (_, tecnicoFiltro, _) = ResolverAmbitoTerritorial();
            if (!tecnicoFiltro.HasValue || tecnicoFiltro.Value <= 0)
                throw new UnauthorizedAccessException("No se pudo identificar al técnico.");

            var comunidad = await _comunidadesService.Detalle(iCveComunidad)
                ?? throw new KeyNotFoundException("Comunidad no encontrada.");
            if (comunidad.iCveTecnico != tecnicoFiltro.Value)
                throw new UnauthorizedAccessException("El productor no pertenece a sus comunidades asignadas.");
        }

        [HttpGet]
        [Route("SuspensionSembrandoVida/{iCveComunidad:int}")]
        public async Task<IActionResult> ListarSuspensionSembrandoVida(int iCveComunidad)
        {
            return await HandleAsync(async () =>
            {
                await ValidarAccesoTerritorialComunidad(iCveComunidad);
                return await _documentosService.ListarSuspensionSembrandoVida(iCveComunidad);
            }, "Consulta de formatos de suspensión exitosa");
        }

        [HttpPost]
        [Route("SubirSuspensionSembrandoVida")]
        public async Task<IActionResult> SubirSuspensionSembrandoVida([FromForm] IFormFile file, [FromForm] int iCveProductor, [FromForm] int iTipoDocumento)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede subir los formatos de suspensión.");

                var productor = await _productorRepository.ObtenerPorId(iCveProductor)
                    ?? throw new KeyNotFoundException("Productor no encontrado.");
                await ValidarTecnicoPropietarioComunidad(productor.iCveComunidad);

                int idUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                return await _documentosService.SubirSuspensionSembrandoVida(file, iCveProductor, iTipoDocumento, idUsuario);
            }, "Formato de suspensión subido exitosamente");
        }

        [HttpDelete]
        [Route("EliminarSuspensionSembrandoVida/{iCveDocumentoSuspension:int}")]
        public async Task<IActionResult> EliminarSuspensionSembrandoVida(int iCveDocumentoSuspension)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede eliminar los formatos de suspensión.");

                var documento = await _documentosService.ObtenerSuspensionSembrandoVida(iCveDocumentoSuspension);
                await ValidarTecnicoPropietarioComunidad(documento.iCveComunidad);

                int idUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                return await _documentosService.EliminarSuspensionSembrandoVida(iCveDocumentoSuspension, idUsuario);
            }, "Formato de suspensión eliminado exitosamente");
        }

        [HttpGet]
        [Route("DescargarSuspensionSembrandoVida/{iCveDocumentoSuspension:int}")]
        public async Task<IActionResult> DescargarSuspensionSembrandoVida(int iCveDocumentoSuspension)
        {
            try
            {
                var documento = await _documentosService.ObtenerSuspensionSembrandoVida(iCveDocumentoSuspension);
                await ValidarAccesoTerritorialComunidad(documento.iCveComunidad);

                var (contenido, contentType, nombreDescarga) = await _documentosService.DescargarSuspensionSembrandoVida(documento);
                return File(contenido, contentType, nombreDescarga);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { status = false, msg = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }
    }
}
