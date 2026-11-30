using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Text.Json;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Tecnicos
{
    [Route("api/[controller]")]
    [Authorize]
    public class TecnicosController : BaseApiController
    {
        private readonly ITecnicosService _tecnicosService;
        public TecnicosController(ITecnicosService tecnicosService)
        {
            _tecnicosService = tecnicosService;
        }

        [HttpGet]
        [Route("Leer_V_DatosTecnico/{iCveTecnico:int}")]
        public async Task<IActionResult> Leer_V_DatosTecnico([FromRoute] int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.Leer_V_DatosTecnico(iCveTecnico), "Tecnicos/Leer_V_DatosTecnico Exitoso");
        }

        [HttpPost]
        [Route("REDABI_Leer_Lista_V_DatosTecnico")]
        public async Task<IActionResult> REDABI_Leer_Lista_V_DatosTecnico([FromBody] REDABI_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_V_DatosTecnico(item), "Tecnicos/REDABI_Leer_Lista_V_DatosTecnico Exitoso");
        }

        [HttpPost]
        [Route("REDABI_Leer_Lista_V_DatosTecnico_Conteos")]
        public async Task<IActionResult> REDABI_Leer_Lista_V_DatosTecnico_Conteos([FromBody] REDABI_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_V_DatosTecnico_Conteos(item), "Tecnicos/REDABI_Leer_Lista_V_DatosTecnico_Conteos Exitoso");
        }

        [HttpPost]
        [Route("REDABI_ADD_V_DatosTecnico")]
        public async Task<IActionResult> REDABI_ADD_V_DatosTecnico([FromBody] V_DatosTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_ADD_V_DatosTecnico(item), "Tecnicos/REDABI_ADD_V_DatosTecnico Exitoso");
        }

        [HttpPut]
        [Route("REDABI_Editar_V_DatosTecnico")]
        public async Task<IActionResult> REDABI_Editar_V_DatosTecnico([FromBody] V_DatosTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Editar_V_DatosTecnico(item), "Tecnicos/REDABI_Editar_V_DatosTecnico Exitoso");
        }

        [HttpPut()]
        [Route("REDABI_DarDeBajaTecnico")]
        public async Task<IActionResult> REDABI_DarDeBajaTecnico([FromBody] REDABI_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_DarDeBajaTecnico(item), "Tecnicos/REDABI_DarDeBajaTecnico Exitoso");
        }

        [HttpPut()]
        [Route("REDABI_ReincorporarTecnico")]
        public async Task<IActionResult> REDABI_ReincorporarTecnico([FromBody] REDABI_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_ReincorporarTecnico(item), "Tecnicos/REDABI_ReincorporarTecnico Exitoso");
        }

        [HttpPut]
        [Route("REDABI_Actualizar_EstatusTecnico")]
        public async Task<IActionResult> REDABI_Actualizar_EstatusTecnico([FromBody] List<V_DatosTecnicoDTO> items)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Actualizar_EstatusTecnico(items), "Tecnicos/REDABI_Actualizar_EstatusTecnico Exitoso");
        }

        [HttpPost()]
        [Route("REDABI_ValidarTecnico")]
        public async Task<IActionResult> REDABI_ValidarTecnico([FromBody] REDABI_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_ValidarTecnico(item), "Tecnicos/REDABI_ValidarTecnico Exitoso");
        }

        [HttpPost]
        [Route("REDABI_InsertTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> REDABI_InsertTecnicoEntidadMunicipioSecundario([FromBody] REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_InsertTecnicoEntidadMunicipioSecundario(dto), "REDABI_InsertTecnicoEntidadMunicipioSecundario Exitoso");
        }

        [HttpGet]
        [Route("REDABI_GetTecnicoEntidadesMunicipiosSecundarios/{iCveTecnico:int}")]
        public async Task<IActionResult> REDABI_GetTecnicoEntidadesMunicipiosSecundarios([FromRoute] int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_GetTecnicoEntidadesMunicipiosSecundarios(iCveTecnico), "REDABI_GetTecnicoEntidadesMunicipiosSecundarios Exitoso");
        }

        [HttpPut]
        [Route("REDABI_UpdateTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> REDABI_UpdateTecnicoEntidadMunicipioSecundario([FromBody] REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_UpdateTecnicoEntidadMunicipioSecundario(dto), "REDABI_UpdateTecnicoEntidadMunicipioSecundario Exitoso");
        }

        [HttpPut]
        [Route("REDABI_DeleteTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> REDABI_DeleteTecnicoEntidadMunicipioSecundario([FromBody] REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_DeleteTecnicoEntidadMunicipioSecundario(dto), "REDABI_DeleteTecnicoEntidadMunicipioSecundario Exitoso");
        }

        [HttpGet]
        [Route("REDABI_Leer_Lista_UbicacionesAdicionales/{iCveTecnico:int}")]
        public async Task<IActionResult> REDABI_Leer_Lista_UbicacionesAdicionales(int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_UbicacionesAdicionales(iCveTecnico), "REDABI_Leer_Lista_UbicacionesAdicionales Exitoso");
        }

        [HttpPost]
        [Route("REDABI_Upsert_UbicacionAdicional")]
        public async Task<IActionResult> REDABI_Upsert_UbicacionAdicional([FromBody] REDABI_Tecnico_UbicacionAdicionalDTO item)
        {
           
            return await HandleAsync(async () => await _tecnicosService.REDABI_Upsert_UbicacionAdicional(item), "REDABI_Upsert_UbicacionAdicional Exitoso");
        }

        [HttpDelete]
        [Route("REDABI_Eliminar_UbicacionAdicional/{iCveTecnicoUbicacion:int}")]
        public async Task<IActionResult> REDABI_Eliminar_UbicacionAdicional(int iCveTecnicoUbicacion)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Eliminar_UbicacionAdicional(iCveTecnicoUbicacion), "REDABI_Eliminar_UbicacionAdicional Exitoso");
        }

        [HttpGet]
        [Route("REDABI_Leer_Lista_CatSexo")]
        public async Task<IActionResult> REDABI_Leer_Lista_CatSexo()
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_CatSexo(), "Catálogo Sexo Exitoso");
        }

        [HttpGet]
        [Route("REDABI_Leer_Lista_CatGradoAcademico")]
        public async Task<IActionResult> REDABI_Leer_Lista_CatGradoAcademico()
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_CatGradoAcademico(), "Catálogo Grado Académico Exitoso");
        }

        [HttpGet]
        [Route("REDABI_Leer_Lista_CatEstatusAcademico")]
        public async Task<IActionResult> REDABI_Leer_Lista_CatEstatusAcademico()
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_Leer_Lista_CatEstatusAcademico(), "Catálogo Estatus Académico Exitoso");
        }

        [HttpPost]
        [Route("REDABI_EnviarCorreoInscripcion")]
        public async Task<IActionResult> REDABI_EnviarCorreoInscripcion([FromBody] List<int> iCveTecnicos)
        {
            return await HandleAsync(async () => await _tecnicosService.REDABI_EnviarCorreoInscripcion(iCveTecnicos), "Envío de correos de inscripción exitoso");
        }
    }
}
