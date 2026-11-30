using REDABI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.API.Controllers.Comunidades
{
    [Route("api/[controller]")]
    [Authorize]
    public class ComunidadesController : BaseApiController
    {
        private readonly IComunidadesService _service;
        private readonly IProductorService _productorService;

        public ComunidadesController(IComunidadesService service, IProductorService productorService)
        {
            _service = service;
            _productorService = productorService;
        }

        private async Task<REDABI_ComunidadesMilperaDTO> ValidarAccesoTerritorialComunidad(int iCveComunidad)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();

            var comunidad = await _service.Detalle(iCveComunidad);
            if (comunidad == null)
                throw new KeyNotFoundException("Comunidad no encontrada.");

            // 1. Nivel Central: Supervisión nacional autorizada
            if (esNC) return comunidad;

            // 2. Si el usuario que consulta es Técnico (su token trae iCveTecnico forzado):
            //    Sólo puede interactuar con sus comunidades asignadas.
            if (tecnicoFiltro.HasValue && tecnicoFiltro.Value > 0)
            {
                if (comunidad.iCveTecnico != tecnicoFiltro.Value)
                {
                    throw new UnauthorizedAccessException("Acceso denegado: No cuenta con autorización para consultar o gestionar comunidades de otro técnico.");
                }
                return comunidad;
            }

            // 3. Si el usuario que consulta es Estatal (sin técnico asignado, pero con entidadFiltro):
            //    Sólo puede interactuar con comunidades de su Estado.
            if (entidadFiltro.HasValue && entidadFiltro.Value > 0)
            {
                if (comunidad.iCveEntidadFederativa != entidadFiltro.Value)
                {
                    throw new UnauthorizedAccessException("Acceso denegado: La comunidad pertenece a otra entidad federativa fuera de su demarcación asignada.");
                }
                return comunidad;
            }

            throw new UnauthorizedAccessException("Acceso denegado: Usuario sin demarcación territorial asignada.");
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista([FromQuery] int? iCveTecnico = null, [FromQuery] int? iCveEntidadFederativa = null, [FromQuery] bool bActivo = true)
        {
            var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial(iCveEntidadFederativa, iCveTecnico);
            return await HandleAsync(async () => {
                var lista = await _service.Lista(tecnicoFiltro, bActivo);
                if (entidadFiltro.HasValue && entidadFiltro.Value > 0)
                {
                    lista = lista.FindAll(c => c.iCveEntidadFederativa == entidadFiltro.Value);
                }
                return lista;
            }, "Comunidades/Lista Exitoso");
        }

        [HttpGet]
        [Route("Detalle/{id:int}")]
        public async Task<IActionResult> Detalle(int id)
        {
            return await HandleAsync(async () => {
                if (!await ValidarPermisoRol("REDABI_ListaComunidades", "consulta") && !await ValidarPermisoRol("REDABI_RegistroComunidad", "consulta"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos de consulta en este módulo.");

                return await ValidarAccesoTerritorialComunidad(id);
            }, "Comunidades/Detalle Exitoso");
        }

        [HttpPost]
        [Route("Crear")]
        public async Task<IActionResult> Crear([FromBody] REDABI_ComunidadesMilperaDTO item)
        {
            return await HandleAsync(async () => {
                if (!await ValidarPermisoRol("REDABI_RegistroComunidad", "registro"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos para registrar comunidades.");

                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                if (tecnicoFiltro.HasValue && tecnicoFiltro.Value > 0)
                {
                    item.iCveTecnico = tecnicoFiltro.Value;
                }
                if (!esNC && entidadFiltro.HasValue && entidadFiltro.Value > 0)
                {
                    item.iCveEntidadFederativa = entidadFiltro.Value;
                }

                item.iCveUsuarioRegistro = ObtenerIdUsuarioActual() ?? 0;
                return await _service.Crear(item);
            }, "Comunidades/Crear Exitoso");
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] REDABI_ComunidadesMilperaDTO item)
        {
            return await HandleAsync(async () =>
            {
                if (!await ValidarPermisoRol("REDABI_RegistroComunidad", "actualizacion"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos para modificar comunidades.");

                var comunidadExistente = await ValidarAccesoTerritorialComunidad(item.iCveComunidad);

                var (entidadFiltro, tecnicoFiltro, esNC) = ResolverAmbitoTerritorial();
                if (tecnicoFiltro.HasValue && tecnicoFiltro.Value > 0)
                {
                    // Un técnico NO puede transferir ni cambiar el dueño de la comunidad desde edición
                    item.iCveTecnico = tecnicoFiltro.Value;
                }
                else
                {
                    // Si edita un Estatal o Central, si no se envió técnico se preserva el técnico titular existente
                    if (item.iCveTecnico <= 0)
                    {
                        item.iCveTecnico = comunidadExistente.iCveTecnico;
                    }
                }

                item.iCveUsuarioRegistro = ObtenerIdUsuarioActual() ?? 0;
                string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                string userAgent = Request.Headers["User-Agent"].ToString();

                var ok = await _service.Editar(item, ip, userAgent);
                if (!ok) throw new Exception("Comunidad no encontrada");
                return true;
            }, "Comunidades/Editar Exitoso");
        }

        [HttpPost]
        [Route("TransferirComunidad")]
        public async Task<IActionResult> TransferirComunidad([FromBody] REDABI_TransferirComunidadDTO request)
        {
            return await HandleAsync(async () =>
            {
                if (!await ValidarPermisoRol("REDABI_TransferenciaComunidades", "actualizacion"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos para transferir comunidades.");

                return await _service.TransferirComunidad(request);
            }, "Comunidad transferida con éxito");
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}/{usuarioBaja:int}")]
        public async Task<IActionResult> Eliminar(int id, int usuarioBaja)
        {
            return await HandleAsync(async () =>
            {
                if (!await ValidarPermisoRol("REDABI_ListaComunidades", "observaciones") && !await ValidarPermisoRol("REDABI_RegistroComunidad", "observaciones"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos para dar de baja comunidades.");

                await ValidarAccesoTerritorialComunidad(id);

                int idUsuario = ObtenerIdUsuarioActual() ?? usuarioBaja;
                string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
                string userAgent = Request.Headers["User-Agent"].ToString();

                var ok = await _service.Eliminar(id, idUsuario, ip, userAgent);
                if (!ok) throw new Exception("Comunidad no encontrada");
                return true;
            }, "Comunidades/Eliminar Exitoso");
        }

        [HttpPut]
        [Route("Reactivar/{id:int}")]
        public async Task<IActionResult> Reactivar(int id)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (!RolesSistema.PuedeReincorporar(rolClaim, User.IsInRole("Administrador")))
                    throw new UnauthorizedAccessException("Solo los roles 0 y 6 tienen permisos para reincorporar comunidades.");

                if (!await ValidarPermisoRol("REDABI_ListaComunidades", "actualizacion") && !await ValidarPermisoRol("REDABI_RegistroComunidad", "actualizacion"))
                    throw new UnauthorizedAccessException("Su rol no cuenta con permisos para reactivar comunidades.");

                await ValidarAccesoTerritorialComunidad(id);

                int idUsuario = ObtenerIdUsuarioActual() ?? 1;
                var ok = await _service.Reactivar(id, idUsuario);
                if (!ok) throw new Exception("Comunidad no encontrada");
                return true;
            }, "Comunidades/Reactivar Exitoso");
        }

        [HttpGet]
        [Route("Caracteristicas/{id:int}")]
        public async Task<IActionResult> Caracteristicas(int id)
        {
            return await HandleAsync(async () => {
                await ValidarAccesoTerritorialComunidad(id);
                return await _service.ObtenerCaracteristicas(id);
            }, "Comunidades/Caracteristicas Exitoso");
        }

        [HttpGet]
        [Route("ValidarCoordenadas/{lat}/{lon}")]
        public async Task<IActionResult> ValidarCoordenadas(string lat, string lon)
        {
            return await HandleAsync(async () => {
                double parsedLat = double.Parse(lat, System.Globalization.CultureInfo.InvariantCulture);
                double parsedLon = double.Parse(lon, System.Globalization.CultureInfo.InvariantCulture);

                // Validación geográfica básica de la República Mexicana: Lat [14.0, 33.5], Lon [-119.0, -86.0]
                if (parsedLat < 14.0 || parsedLat > 33.5 || parsedLon < -119.0 || parsedLon > -86.0)
                {
                    return null; // Fuera del territorio mexicano
                }

                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryFirstOrDefaultAsync<string>(
                    conn,
                    "dbo.SP_REDABI_ValidarCoordenadas",
                    new { lat = parsedLat, lon = parsedLon },
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Comunidades/ValidarCoordenadas Exitoso");
        }

        [HttpGet]
        [Route("ObtenerSiguienteClave/{entidad:int}/{municipio:int}/{localidad}")]
        public async Task<IActionResult> ObtenerSiguienteClave(int entidad, int municipio, string localidad)
        {
            return await HandleAsync(async () => await _service.ObtenerSiguienteClave(entidad, municipio, localidad), "Comunidades/ObtenerSiguienteClave Exitoso");
        }

        [HttpPut]
        [Route("MarcarExpedienteCompleto/{id:int}/{bCompleto}")]
        public async Task<IActionResult> MarcarExpedienteCompleto(int id, bool bCompleto)
        {
            return await HandleAsync(async () =>
            {
                await ValidarAccesoTerritorialComunidad(id);
                var ok = await _service.MarcarExpedienteCompleto(id, bCompleto);
                if (!ok) throw new Exception("No se pudo marcar el expediente de la comunidad");
                return true;
            }, "Comunidades/MarcarExpedienteCompleto Exitoso");
        }

        /// <summary>
        /// Genera el acta de integración del comité comunitario en formato Word.
        /// </summary>
        /// <param name="idComunidad">ID de la comunidad para la que se genera el acta.</param>
        [HttpGet]
        [Route("GenerarActaComite/{idComunidad:int}")]
        public async Task<IActionResult> GenerarActaComite(int idComunidad)
        {
            await ValidarAccesoTerritorialComunidad(idComunidad);
            var fileBytes = await _service.GenerarActaComiteWord(idComunidad);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Acta_Comite_Comunidad_{idComunidad}.docx");
        }

        /// <summary>
        /// Genera el acta de integración del comité comunitario (Word .docx)
        /// </summary>
        [HttpGet]
        [Route("GenerarActaComitePdf/{idComunidad:int}")]
        public async Task<IActionResult> GenerarActaComitePdf(int idComunidad)
        {
            await ValidarAccesoTerritorialComunidad(idComunidad);
            var fileBytes = await _service.GenerarActaComiteWord(idComunidad);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Acta_Comite_Comunidad_{idComunidad}.docx");
        }

        /// <summary>
        /// Genera la Validacion Territorial Parcela AnexoIII
        /// </summary>
        /// <param name="iCveParcela">ID de la parcela para la que se genera el anexo.</param>
        [HttpGet]
        [Route("GenerarValidacionTerritorialParcelaAnexoIII/{iCveParcela:int}")]
        public async Task<IActionResult> GenerarValidacionTerritorialParcelaAnexoIII(int iCveParcela)
        {
            var fileBytes = await _service.GenerarValidacionTerritorialParcelaAnexoIII(iCveParcela);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Validacion_Territorial_Parcela_AnexoIII_{iCveParcela}.docx");
        }

        /// <summary>
        /// Genera la Validacion Territorial Parcela AnexoIII (Word .docx)
        /// </summary>
        [HttpGet]
        [Route("GenerarValidacionTerritorialParcelaAnexoIIIPdf/{iCveParcela:int}")]
        public async Task<IActionResult> GenerarValidacionTerritorialParcelaAnexoIIIPdf(int iCveParcela)
        {
            var fileBytes = await _service.GenerarValidacionTerritorialParcelaAnexoIII(iCveParcela);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Validacion_Territorial_Parcela_AnexoIII_{iCveParcela}.docx");
        }

        /// <summary>
        /// Genera el Convenio de Concertación (Anexo VII) en formato DOCX
        /// </summary>
        [HttpGet]
        [Route("GenerarConvenioConcertacionAnexoVII/{idComunidad:int}")]
        public async Task<IActionResult> GenerarConvenioConcertacionAnexoVII(int idComunidad)
        {
            await ValidarAccesoTerritorialComunidad(idComunidad);
            var fileBytes = await _service.GenerarConvenioConcertacionAnexoVII(idComunidad);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Convenio_Concertacion_Milpateca_AnexoVII_{idComunidad}.docx");
        }

        /// <summary>
        /// Genera el Convenio de Concertación (Anexo VII) (Word .docx)
        /// </summary>
        [HttpGet]
        [Route("GenerarConvenioConcertacionAnexoVIIPdf/{idComunidad:int}")]
        public async Task<IActionResult> GenerarConvenioConcertacionAnexoVIIPdf(int idComunidad)
        {
            await ValidarAccesoTerritorialComunidad(idComunidad);
            var fileBytes = await _service.GenerarConvenioConcertacionAnexoVII(idComunidad);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Convenio_Concertacion_Milpateca_AnexoVII_{idComunidad}.docx");
        }

        [HttpGet]
        [Route("ObtenerDatosAnexoVII/{idComunidad:int}")]
        public async Task<IActionResult> ObtenerDatosAnexoVII(int idComunidad)
        {
            var (_, _, esNC) = ResolverAmbitoTerritorial();
            return await HandleAsync(async () => {
                await ValidarAccesoTerritorialComunidad(idComunidad);
                var datos = await _service.ObtenerDatosAnexoVII(idComunidad);
                if (datos != null && !esNC && !string.IsNullOrEmpty(datos.cClabeInterbancaria))
                {
                    datos.cClabeInterbancaria = EnmascararDatoFinanciero(datos.cClabeInterbancaria);
                }
                return datos;
            }, "ObtenerDatosAnexoVII Exitoso");
        }

        [HttpPost]
        [Route("GuardarAnexoVII")]
        public async Task<IActionResult> GuardarAnexoVII([FromBody] REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO modelo)
        {
            return await HandleAsync(async () => {
                await ValidarAccesoTerritorialComunidad(modelo.iCveComunidad);
                return await _service.GuardarAnexoVII(modelo);
            }, "GuardarAnexoVII Exitoso");
        }

        [HttpGet]
        [Route("ParcelasProductoresComunidad/{iCveComunidad:int}")]
        public async Task<IActionResult> ParcelasProductoresComunidad(int iCveComunidad)
        {
            return await HandleAsync(async () => {
                await ValidarAccesoTerritorialComunidad(iCveComunidad);
                return await _service.ObtenerParcelasProductoresComunidad(iCveComunidad);
            }, "ParcelasProductoresComunidad Exitoso");
        }

        [HttpGet]
        [Route("DescargarAnexoII/{iCveComunidad:int}")]
        public async Task<IActionResult> DescargarAnexoII(int iCveComunidad)
        {
            await ValidarAccesoTerritorialComunidad(iCveComunidad);
            var fileBytes = await _service.GenerarAnexoII(0, iCveComunidad);
            string fileName = $"AnexoII_{iCveComunidad}.docx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }

        [HttpGet]
        [Route("DescargarAnexoXVII/{iCveProductor:int}")]
        public async Task<IActionResult> DescargarAnexoXVII(int iCveProductor)
        {
            return await HandleAsync(async () =>
            {
                var fileBytes = await _service.GenerarAnexoXVII(iCveProductor);
                string fileName = $"AnexoXVII_{iCveProductor}.docx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }, "Descargar Anexo XVII");
        }

        [HttpGet]
        [Route("DescargarAnexoXVIII/{iCveProductor:int}")]
        public async Task<IActionResult> DescargarAnexoXVIII(int iCveProductor)
        {
            return await HandleAsync(async () => {
                var fileBytes = await _service.GenerarAnexoXVIII(iCveProductor);
                string fileName = $"AnexoXVIII_{iCveProductor}.docx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }, "Descargar Anexo XVIII");
        }

        [HttpGet]
        [Route("DescargarAnexoVII/{iCveComunidad:int}")]
        public async Task<IActionResult> DescargarAnexoVII(int iCveComunidad)
        {
            await ValidarAccesoTerritorialComunidad(iCveComunidad);
            var fileBytes = await _service.GenerarAnexoVII(0, iCveComunidad);
            string fileName = $"AnexoVII_{iCveComunidad}.docx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }
    
        [HttpGet]
        [Route("ValidarElegibilidadTarjeta/{iCveComunidad:int}")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ValidarElegibilidadTarjeta(int iCveComunidad)
        {
            return await HandleAsync(async () =>
            {
                await ValidarAccesoTerritorialComunidad(iCveComunidad);
                return await _service.ValidarElegibilidadTarjeta(iCveComunidad);
            }, "ValidarElegibilidadTarjeta Exitoso");
        }

        [HttpPost]
        [Route("GuardarDatosComiteTitular")]
        public async Task<IActionResult> GuardarDatosComiteTitular([FromBody] REDABI_GuardarComiteTitularDTO modelo)
        {
            return await HandleAsync(async () =>
            {
                await ValidarAccesoTerritorialComunidad(modelo.iCveComunidad);
                modelo.iCveUsuarioModifico = ObtenerIdUsuarioActual() ?? modelo.iCveUsuarioModifico;
                return await _service.GuardarDatosComiteTitular(modelo);
            }, "GuardarDatosComiteTitular Exitoso");
        }

        [HttpGet]
        [Route("SembrandoVida/{id:int}")]
        public async Task<IActionResult> SembrandoVida(int id)
        {
            return await HandleAsync(async () =>
            {
                await ValidarAccesoTerritorialComunidad(id);
                return await _service.ListaSembrandoVida(id);
            }, "Comunidades/SembrandoVida Exitoso");
        }

        [HttpPut]
        [Route("DeclararSembrandoVida/{id:int}")]
        public async Task<IActionResult> DeclararSembrandoVida(int id, [FromBody] REDABI_DeclararSembrandoVidaDTO modelo)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede firmar la declaración de Sembrando Vida.");
                await ValidarAccesoTerritorialComunidad(id);
                var iCveUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                var ok = await _service.DeclararSembrandoVida(id, iCveUsuario, modelo?.iCveProductoresSembrandoVida ?? new List<int>());
                if (!ok) throw new Exception("No se pudo guardar la declaración de Sembrando Vida");
                return true;
            }, "Comunidades/DeclararSembrandoVida Exitoso");
        }

        [HttpPut]
        [Route("SembrandoVida/DeclararSi/{iCveProductor:int}")]
        public async Task<IActionResult> DeclararSiSembrandoVida(int iCveProductor)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede declarar a un productor de Sembrando Vida.");

                var (_, tecnicoFiltro, _) = ResolverAmbitoTerritorial();
                if (!tecnicoFiltro.HasValue || tecnicoFiltro.Value <= 0)
                    throw new UnauthorizedAccessException("No se pudo identificar al técnico.");

                var productor = await _productorService.ObtenerPorId(iCveProductor)
                    ?? throw new KeyNotFoundException("Productor no encontrado.");

                var comunidad = await _service.Detalle(productor.iCveComunidad)
                    ?? throw new KeyNotFoundException("Comunidad no encontrada.");
                if (comunidad.iCveTecnico != tecnicoFiltro.Value)
                    throw new UnauthorizedAccessException("El productor no pertenece a sus comunidades asignadas.");

                var iCveUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                var ok = await _service.DeclararSiSembrandoVida(iCveProductor, iCveUsuario);
                if (!ok) throw new Exception("No se pudo declarar al productor en Sembrando Vida");
                return true;
            }, "Comunidades/SembrandoVida/DeclararSi Exitoso");
        }

        [HttpGet]
        [Route("SembrandoVida/CartasLista")]
        public async Task<IActionResult> CartasSembrandoVidaLista()
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede descargar las cartas de Sembrando Vida.");

                var iCveUsuario = ObtenerIdUsuarioActual() ?? throw new UnauthorizedAccessException("No se pudo identificar al usuario.");
                return await _service.ObtenerCartasSembrandoVidaLista(iCveUsuario);
            }, "Lista de cartas Sembrando Vida obtenida exitosamente");
        }

        [HttpPost]
        [Route("DescargarCartasSembrandoVida")]
        public async Task<IActionResult> DescargarCartasSembrandoVida([FromBody] REDABI_DescargarCartasSembrandoVidaDTO request)
        {
            return await HandleAsync(async () =>
            {
                var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
                if (rolClaim != "1")
                    throw new UnauthorizedAccessException("Solo el técnico puede descargar las cartas de Sembrando Vida.");

                if (request == null || request.iCveProductores == null || request.iCveProductores.Count == 0)
                    throw new ArgumentException("Selecciona al menos un productor.");

                if (string.IsNullOrWhiteSpace(request.dFecha) || !DateTime.TryParse(request.dFecha, out DateTime fecha))
                    throw new ArgumentException("La fecha es obligatoria.");

                var iCveUsuario = ObtenerIdUsuarioActual();
                if (!iCveUsuario.HasValue)
                    throw new UnauthorizedAccessException("No se pudo identificar al usuario.");

                var fileBytes = await _service.GenerarCartasSembrandoVida(iCveUsuario.Value, request.iCveProductores, fecha);
                string fileName = $"Cartas_SembrandoVida_{fecha:yyyy-MM-dd}.docx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }, "Cartas Sembrando Vida generadas exitosamente");
        }
    }
}