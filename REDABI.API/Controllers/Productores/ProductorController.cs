using REDABI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.API.Controllers;
using System;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Productores
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductorController : BaseApiController
    {
        private readonly IProductorService _productorService;

        public ProductorController(IProductorService productorService)
        {
            _productorService = productorService;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista([FromQuery] int? iCveTecnico, [FromQuery] int? iCveComunidad, [FromQuery] int? iCveEntidad, [FromQuery] bool bActivo = true)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial(iCveEntidad, iCveTecnico);
            return await HandleAsync(async () => {
                var lista = await _productorService.Lista(tecnicoFiltro, iCveComunidad, bActivo);
                if (entidadFiltro.HasValue && entidadFiltro.Value > 0)
                {
                    lista = lista.FindAll(p => p.iCveEntidadFederativa == entidadFiltro.Value);
                }
                return lista;
            }, "Lista productores");
        }

        [HttpPost]
        [Route("Crear")]
        public async Task<IActionResult> Crear([FromBody] REDABI_ProductorDTO item)
        {
            return await HandleAsync(async () => {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                return await _productorService.Crear(item);
            }, "Crear productor");
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] REDABI_ProductorDTO item)
        {
            return await HandleAsync(async () => {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                return await _productorService.Editar(item);
            }, "Editar productor");
        }

        [HttpDelete]
        [Route("Eliminar/{id}/{usuarioBaja}")]
        public async Task<IActionResult> Eliminar(int id, int usuarioBaja, [FromQuery] string? cMotivo)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? usuarioBaja;
            return await HandleAsync(async () => await _productorService.Eliminar(id, idUsuario, cMotivo), "Eliminar productor");
        }

        [HttpPut]
        [Route("Reincorporar/{id}/{usuario}")]
        public async Task<IActionResult> Reincorporar(int id, int usuario, [FromBody] REDABI_ReincorporarProductorDTO item)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? usuario;
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (!RolesSistema.PuedeReincorporar(rolClaim, User.IsInRole("Administrador")))
                    throw new UnauthorizedAccessException("Solo los roles 0 y 6 tienen permisos para reincorporar productores.");

                string cMotivo = item?.cMotivo?.Trim() ?? "";
                if (cMotivo.Length < 20)
                    throw new InvalidOperationException("El motivo de la reincorporación es obligatorio (mínimo 20 caracteres).");
                if (cMotivo.Length > 500)
                    throw new InvalidOperationException("El motivo de la reincorporación no puede exceder 500 caracteres.");
                return await _productorService.Reincorporar(id, idUsuario, cMotivo);
            }, "Reincorporar productor");
        }

        [HttpPost]
        [Route("Migrar")]
        public async Task<IActionResult> Migrar(int origen, int destino, int usuario, string motivo)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? usuario;
            return await HandleAsync(async () => await _productorService.MigrarProductores(origen, destino, idUsuario, motivo), "Migrar productores");
        }

        [HttpPost]
        [Route("TransferirProductorComunidad")]
        public async Task<IActionResult> TransferirProductorComunidad([FromBody] System.Text.Json.JsonElement payload)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? (payload.TryGetProperty("iCveUsuarioCambio", out var u) ? u.GetInt32() : 0);
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryFirstOrDefaultAsync<dynamic>(conn,
                    "EXEC dbo.REDABI_Transferir_Productor_Comunidad @iCveProductor, @iCveComunidadNueva, @iCveUsuarioCambio, @cMotivo",
                    new {
                        iCveProductor = payload.GetProperty("iCveProductor").GetInt32(),
                        iCveComunidadNueva = payload.GetProperty("iCveComunidadNueva").GetInt32(),
                        iCveUsuarioCambio = idUsuario,
                        cMotivo = payload.TryGetProperty("cMotivo", out var mot) ? mot.GetString() : ""
                    });
            }, "Transferir productor a otra comunidad");
        }

        [HttpGet]
        [Route("EsPeriodoValido")]
        public async Task<IActionResult> EsPeriodoValido()
        {
            return await HandleAsync(async () => await _productorService.EsPeriodoCapturaValido(), "Periodo válido");
        }

        [HttpGet]
        [Route("ListaPeriodos")]
        public async Task<IActionResult> ListaPeriodos()
        {
            return await HandleAsync(async () => await _productorService.ListaPeriodos(), "Lista periodos");
        }

        [HttpPost]
        [Route("GestionarPeriodo")]
        public async Task<IActionResult> GestionarPeriodo([FromBody] REDABI_PeriodosCapturaDTO item)
        {
            return await HandleAsync(async () => await _productorService.GestionarPeriodo(item), "Gestionar periodo");
        }

        [HttpPost]
        [Route("GenerarFolioAnexo/{id}")]
        public async Task<IActionResult> GenerarFolioAnexo(int id)
        {
            return await HandleAsync(async () => await _productorService.AsignarFolioAnexo(id), "Generar folio anexo");
        }

        [HttpGet]
        [Route("ObtenerPorId/{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            return await HandleAsync(async () => await _productorService.ObtenerPorId(id), "Obtener productor por id");
        }

        [HttpGet]
        [Route("DescargarAnexoWord/{id}")]
        public async Task<IActionResult> DescargarAnexoWord(int id)
        {
            try
            {
                var prod = await _productorService.ObtenerPorId(id);
                if (prod == null) return NotFound(new { status = false, msg = "Productor no encontrado" });

                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                if (!esNC)
                {
                    if (entidadFiltro.HasValue && prod.iCveEntidadFederativa != entidadFiltro.Value)
                        return StatusCode(403, new { status = false, msg = "Acceso denegado: el productor no pertenece a su entidad federativa asignada." });
                    if (tecnicoFiltro.HasValue && prod.iCveTecnico != tecnicoFiltro.Value)
                        return StatusCode(403, new { status = false, msg = "Acceso denegado: el productor no pertenece a su asignación técnica." });
                }

                var fileBytes = await _productorService.GenerarAnexoWord(id);
                string fileName = $"Anexo_{prod?.cCURP ?? id.ToString()}.docx";
                
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpGet]
        [Route("DescargarConstanciaProductor/{id}")]
        public async Task<IActionResult> DescargarConstanciaProductor(int id)
        {
            try
            {
                var prod = await _productorService.ObtenerPorId(id);
                if (prod == null) return NotFound(new { status = false, msg = "Productor no encontrado" });

                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                if (!esNC)
                {
                    if (entidadFiltro.HasValue && prod.iCveEntidadFederativa != entidadFiltro.Value)
                        return StatusCode(403, new { status = false, msg = "Acceso denegado: el productor no pertenece a su entidad federativa asignada." });
                    if (tecnicoFiltro.HasValue && prod.iCveTecnico != tecnicoFiltro.Value)
                        return StatusCode(403, new { status = false, msg = "Acceso denegado: el productor no pertenece a su asignación técnica." });
                }

                var fileBytes = await _productorService.GenerarConstanciaPdf(id);
                string fileName = $"Constancia_{prod?.cCURP ?? id.ToString()}.pdf";
                return File(fileBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = false, msg = ex.Message });
            }
        }

        [HttpPut]
        [Route("MarcarExpedienteCompleto/{id}/{bCompleto}")]
        public async Task<IActionResult> MarcarExpedienteCompleto(int id, bool bCompleto)
        {
            return await HandleAsync(async () => await _productorService.MarcarExpedienteCompleto(id, bCompleto), "Expediente completado por tecnico");
        }
    }
}
