using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Revision
{
    [Route("api/[controller]")]
    [Authorize]
    public class RevisionController : BaseApiController
    {
        // Revisores: 20 Coordinador de Zona, 13 N23 Estatal, 14 Subgerencia, 21 N23 Nacional.
        // Consulta: 0, 2, 3, 4, 6, 8, 12, 23. El SP vuelve a revisar rol, etapa y alcance.
        private const string RolesRevisores = "13,14,20,21";
        private const string RolesTodos = "0,1,2,3,4,6,8,12,13,14,20,21,23";
        private const string RolesJefe = "14,21";

        private readonly IRevisionService _revisionService;

        public RevisionController(IRevisionService revisionService)
        {
            _revisionService = revisionService;
        }

        private int ObtenerUsuarioToken()
        {
            return ObtenerIdUsuarioLogueado() ?? throw new Exception("No se pudo identificar al usuario de la sesión.");
        }

        private (int idUsuario, int idRol, int? idTecnico, int? idEntidad) ObtenerDatosToken()
        {
            var idUsuario = ObtenerIdUsuarioLogueado() ?? 0;
            var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(ClaimTypes.Role)?.Value ?? "0";
            int.TryParse(rolClaim, out int idRol);

            var ambito = ResolverAmbitoTerritorial();
            return (idUsuario, idRol, ambito.TecnicoEfectivo, ambito.EntidadEfectiva);
        }

        [HttpGet]
        [Route("Lista")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> Lista([FromQuery] string? cPestana = null, [FromQuery] int? iCveEntidadFederativa = null,
            [FromQuery] int? iCveMunicipio = null, [FromQuery] int? iCveTecnico = null, [FromQuery] int? iCveZona = null, [FromQuery] int? iCveRevisor = null, [FromQuery] string? cBusqueda = null,
            [FromQuery] int iPagina = 1, [FromQuery] int iTamPagina = 50)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerLista(ObtenerUsuarioToken(), cPestana, iCveEntidadFederativa, iCveMunicipio, iCveTecnico, iCveZona, iCveRevisor, cBusqueda, iPagina, iTamPagina),
                "Revision/Lista Exitoso"
            );
        }

        [HttpGet]
        [Route("Detalle/{iCveComunidad:int}")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> Detalle(int iCveComunidad)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerDetalle(ObtenerUsuarioToken(), iCveComunidad),
                "Revision/Detalle Exitoso"
            );
        }

        [HttpGet]
        [Route("EdicionPermitida/{iCveComunidad:int}")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> EdicionPermitida(int iCveComunidad)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerEdicionPermitida(ObtenerUsuarioToken(), iCveComunidad),
                "Revision/EdicionPermitida Exitoso"
            );
        }

        [HttpGet]
        [Route("Reporte")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> Reporte()
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerReporte(ObtenerUsuarioToken()),
                "Revision/Reporte Exitoso"
            );
        }

        /// <summary>Técnicos del CZ para su filtro en Revisiones; vacío para los demás roles.</summary>
        [HttpGet]
        [Route("Filtros")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> Filtros([FromQuery] int iCveEntidadFederativa)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerFiltros(ObtenerUsuarioToken(), iCveEntidadFederativa),
                "Revision/Filtros Exitoso"
            );
        }

        [HttpPut]
        [Route("Renglon")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> Renglon([FromBody] REDABI_RevisionRenglonMarcarDTO modelo)
        {
            return await HandleAsync(
                async () => new { cFaltaParaAprobar = await _revisionService.MarcarRenglon(ObtenerUsuarioToken(), modelo) },
                "Revision/Renglon Exitoso"
            );
        }

        [HttpPost]
        [Route("Observacion")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> Observacion([FromBody] REDABI_RevisionCrearObservacionDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.CrearObservacion(ObtenerUsuarioToken(), modelo),
                "Revision/Observacion Exitoso"
            );
        }

        [HttpPost]
        [Route("ConsultaDocumento")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> ConsultaDocumento([FromBody] REDABI_RevisionConsultaDocumentoDTO modelo)
        {
            var (idUsuario, idRol, _, _) = ObtenerDatosToken();
            return await HandleAsync(
                async () => await _revisionService.RegistrarConsultaDocumento(idUsuario, idRol, modelo,
                    HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers["User-Agent"].ToString()),
                "Revision/ConsultaDocumento Exitoso"
            );
        }

        [HttpPut]
        [Route("Dictaminar/{iCveObservacion:int}")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> Dictaminar(int iCveObservacion, [FromBody] REDABI_RevisionDictaminarDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.Dictaminar(ObtenerUsuarioToken(), iCveObservacion, modelo),
                "Revision/Dictaminar Exitoso"
            );
        }

        [HttpPut]
        [Route("Aprobar/{iCveComunidad:int}")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> Aprobar(int iCveComunidad)
        {
            return await HandleAsync(
                async () => new { cEtapa = await _revisionService.Aprobar(ObtenerUsuarioToken(), iCveComunidad) },
                "Revision/Aprobar Exitoso"
            );
        }

        [HttpPut]
        [Route("MandarCorreccion/{iCveComunidad:int}")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> MandarCorreccion(int iCveComunidad)
        {
            return await HandleAsync(
                async () => new { iObservaciones = await _revisionService.MandarCorreccion(ObtenerUsuarioToken(), iCveComunidad) },
                "Revision/MandarCorreccion Exitoso"
            );
        }

        [HttpDelete]
        [Route("Observacion/{iCveObservacion:int}")]
        [Authorize(Roles = RolesRevisores)]
        public async Task<IActionResult> QuitarObservacion(int iCveObservacion)
        {
            return await HandleAsync(
                async () => new { cFaltaParaAprobar = await _revisionService.QuitarObservacion(ObtenerUsuarioToken(), iCveObservacion) },
                "Revision/QuitarObservacion Exitoso"
            );
        }

        [HttpPut]
        [Route("EnviarCorreccion/{iCveComunidad:int}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> EnviarCorreccion(int iCveComunidad)
        {
            return await HandleAsync(
                async () => new { iEnviadas = await _revisionService.EnviarCorreccion(ObtenerUsuarioToken(), iCveComunidad) },
                "Revision/EnviarCorreccion Exitoso"
            );
        }

        [HttpPut]
        [Route("Enviar/{iCveComunidad:int}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Enviar(int iCveComunidad)
        {
            return await HandleAsync(
                async () => new { iCveExpedienteRevision = await _revisionService.Enviar(ObtenerUsuarioToken(), iCveComunidad) },
                "Revision/Enviar Exitoso"
            );
        }

        [HttpPut]
        [Route("Retirar/{iCveComunidad:int}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Retirar(int iCveComunidad)
        {
            return await HandleAsync(
                async () => await _revisionService.Retirar(ObtenerUsuarioToken(), iCveComunidad),
                "Revision/Retirar Exitoso"
            );
        }

        // ==================== ASIGNACIÓN DEL JEFE ====================
        // Subgerencia (14) y N23 Nacional (21). La marca de jefe la revisa el SP; el usuario sale del token.

        [HttpGet]
        [Route("Bandeja")]
        [Authorize(Roles = RolesJefe)]
        public async Task<IActionResult> Bandeja()
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerBandeja(ObtenerUsuarioToken()),
                "Revision/Bandeja Exitoso"
            );
        }

        [HttpPut]
        [Route("AsignarLote")]
        [Authorize(Roles = RolesJefe)]
        public async Task<IActionResult> AsignarLote([FromBody] REDABI_RevisionAsignarLoteDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.AsignarLote(ObtenerUsuarioToken(), modelo),
                "Revision/AsignarLote Exitoso"
            );
        }

        [HttpGet]
        [Route("Seguimiento")]
        [Authorize(Roles = RolesJefe)]
        public async Task<IActionResult> Seguimiento([FromQuery] DateTime? dFecha = null)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerSeguimiento(ObtenerUsuarioToken(), dFecha),
                "Revision/Seguimiento Exitoso"
            );
        }

        [HttpGet]
        [Route("Corte")]
        [Authorize(Roles = RolesJefe)]
        public async Task<IActionResult> Corte()
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerCorte(ObtenerUsuarioToken()),
                "Revision/Corte Exitoso"
            );
        }

        [HttpPut]
        [Route("Corte")]
        [Authorize(Roles = RolesJefe)]
        public async Task<IActionResult> GuardarCorte([FromBody] REDABI_RevisionCorteGuardarDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.GuardarCorte(ObtenerUsuarioToken(), modelo),
                "Revision/GuardarCorte Exitoso"
            );
        }

        // ==================== APERTURAS ====================
        // Abren 2, 6, 12, 13 y 20 (el SP fija el alcance por estado); cierra además el técnico dueño.

        [HttpGet]
        [Route("Aperturas/{iCveComunidad:int}")]
        [Authorize(Roles = RolesTodos)]
        public async Task<IActionResult> Aperturas(int iCveComunidad)
        {
            return await HandleAsync(
                async () => await _revisionService.ObtenerAperturas(ObtenerUsuarioToken(), iCveComunidad),
                "Revision/Aperturas Exitoso"
            );
        }

        [HttpPost]
        [Route("Apertura")]
        [Authorize(Roles = "2,6,12,13,20")]
        public async Task<IActionResult> Abrir([FromBody] REDABI_RevisionAperturaAbrirDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.AbrirApertura(ObtenerUsuarioToken(), modelo),
                "Revision/Apertura Exitoso"
            );
        }

        [HttpPut]
        [Route("Apertura/Cerrar/{iCveApertura:int}")]
        [Authorize(Roles = "1,2,6,12,13,20")]
        public async Task<IActionResult> CerrarApertura(int iCveApertura)
        {
            return await HandleAsync(
                async () => await _revisionService.CerrarApertura(ObtenerUsuarioToken(), iCveApertura),
                "Revision/Apertura/Cerrar Exitoso"
            );
        }

        [HttpGet]
        [Route("Notificaciones")]
        public async Task<IActionResult> Notificaciones()
        {
            return await HandleAsync(async () =>
            {
                var (idUsuario, idRol, idTecnico, idEntidad) = ObtenerDatosToken();
                return await _revisionService.ObtenerNotificaciones(idUsuario, idRol, idTecnico, idEntidad);
            }, "Revision/Notificaciones Exitoso");
        }

        [HttpPut]
        [Route("PersonasProductoras")]
        [Authorize(Roles = "14,21")]
        public async Task<IActionResult> GuardarPersonasProductoras([FromBody] REDABI_RevisionGuardarProductoresDTO modelo)
        {
            return await HandleAsync(
                async () => await _revisionService.GuardarPersonasProductoras(ObtenerUsuarioToken(), modelo),
                "Revision/PersonasProductoras Exitoso"
            );
        }

        [HttpGet]
        [Route("ReporteAvanzaDia")]
        [Authorize(Roles = "14,21")]
        public async Task<IActionResult> DescargarAvanzaDia([FromQuery] DateTime dFecha, [FromQuery] DateTime? dFechaFin = null)
        {
            if (dFechaFin.HasValue && dFechaFin.Value.Date < dFecha.Date)
                return BadRequest("La fecha final no puede ser anterior a la inicial.");
            var bytes = await _revisionService.GenerarExcelAvanzaDia(ObtenerUsuarioToken(), dFecha, dFechaFin);
            var nombreArchivo = $"AVANZA_{SufijoFechas(dFecha, dFechaFin)}_{User.Identity?.Name ?? "REVISOR"}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
        }

        [HttpGet]
        [Route("ReporteNoAvanzaDia")]
        [Authorize(Roles = "14,21")]
        public async Task<IActionResult> DescargarNoAvanzaDia([FromQuery] DateTime dFecha, [FromQuery] DateTime? dFechaFin = null)
        {
            if (dFechaFin.HasValue && dFechaFin.Value.Date < dFecha.Date)
                return BadRequest("La fecha final no puede ser anterior a la inicial.");
            var bytes = await _revisionService.GenerarExcelNoAvanzaDia(ObtenerUsuarioToken(), dFecha, dFechaFin);
            var nombreArchivo = $"NO_AVANZA_{SufijoFechas(dFecha, dFechaFin)}_{User.Identity?.Name ?? "REVISOR"}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
        }

        private static string SufijoFechas(DateTime dFecha, DateTime? dFechaFin) =>
            dFechaFin.HasValue && dFechaFin.Value.Date != dFecha.Date
                ? $"{dFecha:yyyyMMdd}_{dFechaFin.Value:yyyyMMdd}"
                : $"{dFecha:yyyyMMdd}";
    }
}
