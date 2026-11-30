using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.API.Controllers;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;

namespace REDABI.API.Controllers.Parcelas
{
    [Route("api/[controller]")]
    [Authorize]
    public class ParcelasController : BaseApiController
    {
        private readonly IParcelasService _service;
        private readonly IProductorService _productorService;

        public ParcelasController(IParcelasService service, IProductorService productorService)
        {
            _service = service;
            _productorService = productorService;
        }

        [HttpGet]
        [Route("ListaPorProductor/{iCveProductor:int}")]
        public async Task<IActionResult> ListaPorProductor(int iCveProductor)
        {
            return await HandleAsync(async () => await _service.ListaPorProductor(iCveProductor), "Parcelas/ListaPorProductor Exitoso");
        }

        [HttpGet]
        [Route("ListaPorComunidad/{iCveComunidad:int}")]
        public async Task<IActionResult> ListaPorComunidad(int iCveComunidad)
        {
            return await HandleAsync(async () => await _service.ListaPorComunidad(iCveComunidad), "Parcelas/ListaPorComunidad Exitoso");
        }

        [HttpGet]
        [Route("ObtenerSiguienteClaveMAIC/{iCveComunidad:int}/{iCveEntidadFederativa:int}/{iCveMunicipio:int}/{cLocalidad}")]
        public async Task<IActionResult> ObtenerSiguienteClaveMAIC(int iCveComunidad, int iCveEntidadFederativa, int iCveMunicipio, string cLocalidad)
        {
            return await HandleAsync(async () => await _service.ObtenerSiguienteClaveMAIC(iCveComunidad, iCveEntidadFederativa, iCveMunicipio, Uri.UnescapeDataString(cLocalidad)), "Parcelas/ObtenerSiguienteClaveMAIC Exitoso");
        }

        [HttpGet]
        [Route("Detalle/{id:int}")]
        public async Task<IActionResult> Detalle(int id)
        {
            return await HandleAsync(async () => await _service.Detalle(id), "Parcelas/Detalle Exitoso");
        }

        [HttpPost]
        [Route("Crear")]
        public async Task<IActionResult> Crear([FromBody] REDABI_ParcelaDTO item)
        {
            return await HandleAsync(async () => {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                return await _service.Crear(item);
            }, "Parcelas/Crear Exitoso");
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] REDABI_ParcelaDTO item)
        {
            return await HandleAsync(async () =>
            {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                var ok = await _service.Editar(item);
                if (!ok) throw new Exception("Parcela no encontrada");
                return true;
            }, "Parcelas/Editar Exitoso");
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}/{usuarioBaja:int}")]
        public async Task<IActionResult> Eliminar(int id, int usuarioBaja)
        {
            int idUsuario = ObtenerIdUsuarioActual() ?? usuarioBaja;
            return await HandleAsync(async () =>
            {
                var ok = await _service.Eliminar(id, idUsuario);
                if (!ok) throw new Exception("Parcela no encontrada");
                return true;
            }, "Parcelas/Eliminar Exitoso");
        }

        [HttpGet]
        [Route("Variedades_Listar/{iCveParcela:int}")]
        public async Task<IActionResult> Variedades_Listar(int iCveParcela)
        {
            return await HandleAsync(async () => await _service.Variedades_Listar(iCveParcela), "Parcelas/Variedades_Listar Exitoso");
        }

        [HttpPost]
        [Route("Variedades_Crear")]
        public async Task<IActionResult> Variedades_Crear([FromBody] REDABI_Parcelas_VariedadeDTO item)
        {
            return await HandleAsync(async () => {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                return await _service.Variedades_Crear(item);
            }, "Parcelas/Variedades_Crear Exitoso");
        }

        [HttpPut]
        [Route("Variedades_Editar")]
        public async Task<IActionResult> Variedades_Editar([FromBody] REDABI_Parcelas_VariedadeDTO item)
        {
            return await HandleAsync(async () =>
            {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                var ok = await _service.Variedades_Editar(item);
                if (!ok) throw new Exception("Variedad no encontrada");
                return true;
            }, "Parcelas/Variedades_Editar Exitoso");
        }

        [HttpDelete]
        [Route("Variedades_Eliminar/{id:int}")]
        public async Task<IActionResult> Variedades_Eliminar(int id)
        {
            return await HandleAsync(async () =>
            {
                var ok = await _service.Variedades_Eliminar(id);
                if (!ok) throw new Exception("Variedad no encontrada");
                return true;
            }, "Parcelas/Variedades_Eliminar Exitoso");
        }

        [HttpGet]
        [Route("CultivosAsociados_Listar/{iCveParcela:int}")]
        public async Task<IActionResult> CultivosAsociados_Listar(int iCveParcela)
        {
            return await HandleAsync(async () => await _service.CultivosAsociados_Listar(iCveParcela), "Parcelas/CultivosAsociados_Listar Exitoso");
        }

        [HttpPost]
        [Route("CultivosAsociados_Crear")]
        public async Task<IActionResult> CultivosAsociados_Crear([FromBody] REDABI_Parcelas_CultivosAsociadoDTO item)
        {
            return await HandleAsync(async () => {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                return await _service.CultivosAsociados_Crear(item);
            }, "Parcelas/CultivosAsociados_Crear Exitoso");
        }

        [HttpPut]
        [Route("CultivosAsociados_Editar")]
        public async Task<IActionResult> CultivosAsociados_Editar([FromBody] REDABI_Parcelas_CultivosAsociadoDTO item)
        {
            return await HandleAsync(async () =>
            {
                if (!await _productorService.EsPeriodoCapturaValido())
                    throw new InvalidOperationException("El periodo de captura se encuentra cerrado.");
                var ok = await _service.CultivosAsociados_Editar(item);
                if (!ok) throw new Exception("Cultivo asociado no encontrado");
                return true;
            }, "Parcelas/CultivosAsociados_Editar Exitoso");
        }

        [HttpDelete]
        [Route("CultivosAsociados_Eliminar/{id:int}")]
        public async Task<IActionResult> CultivosAsociados_Eliminar(int id)
        {
            return await HandleAsync(async () =>
            {
                var ok = await _service.CultivosAsociados_Eliminar(id);
                if (!ok) throw new Exception("Cultivo asociado no encontrado");
                return true;
            }, "Parcelas/CultivosAsociados_Eliminar Exitoso");
        }
    }
}
