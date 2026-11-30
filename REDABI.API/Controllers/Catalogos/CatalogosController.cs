using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DTO;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Catalogos
{
    [Route("api/[controller]")]
    [Authorize]
    public class CatalogosController : BaseApiController
    {
        private readonly ICatalogosService _catalogosService;

        public CatalogosController(ICatalogosService catalogosService)
        {
            _catalogosService = catalogosService;
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatRegionEntidad/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatRegionEntidad([FromRoute] int iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatRegionEntidad(iCveEntidadFederativa), "Catalogos/Leer_Lista_REDABI_CatRegionEntidad Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCargoTecnico")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCargoTecnico([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCargoTecnico(bActivo), "Catalogos/Leer_Lista_REDABI_CatCargoTecnico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCategoriaCultivo")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCategoriaCultivo([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCategoriaCultivo(bActivo), "Catalogos/Leer_Lista_REDABI_CatCategoriaCultivo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatGrupoIndigena")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatGrupoIndigena()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatGrupoIndigena(), "Catalogos/Leer_Lista_REDABI_CatGrupoIndigena Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatLenguaIndigena")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatLenguaIndigena()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatLenguaIndigena(), "Catalogos/Leer_Lista_REDABI_CatLenguaIndigena Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCultivoSistema/{iCveCategoriaCultivo:int}")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCultivoSistema([FromRoute] int iCveCategoriaCultivo)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCultivoSistema(iCveCategoriaCultivo), "Catalogos/Leer_Lista_REDABI_CatCultivoSistema Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCultivoSistemaCompleto")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCultivoSistemaCompleto()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCultivoSistemaCompleto(), "Catalogos/Leer_Lista_REDABI_CatCultivoSistemaCompleto Exitoso");
        }

        // CRUD
        [HttpPost]
        [Route("REDABI_CatCargoTecnico_Upsert")]
        public async Task<IActionResult> REDABI_CatCargoTecnico_Upsert([FromBody] REDABI_CatCargoTecnicoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatCargoTecnico_Upsert(item), "Catalogos/REDABI_CatCargoTecnico_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatCategoriaCultivo_Upsert")]
        public async Task<IActionResult> REDABI_CatCategoriaCultivo_Upsert([FromBody] REDABI_CatCategoriaCultivoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatCategoriaCultivo_Upsert(item), "Catalogos/REDABI_CatCategoriaCultivo_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatCultivoSistema_Upsert")]
        public async Task<IActionResult> REDABI_CatCultivoSistema_Upsert([FromBody] REDABI_CatCultivoSistemaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatCultivoSistema_Upsert(item), "Catalogos/REDABI_CatCultivoSistema_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatPerfilAcademico_Upsert")]
        public async Task<IActionResult> REDABI_CatPerfilAcademico_Upsert([FromBody] Cat_PerfilAcademicoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatPerfilAcademico_Upsert(item), "Catalogos/REDABI_CatPerfilAcademico_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Cat_PerfilAcademico")]
        public async Task<IActionResult> Leer_Cat_PerfilAcademico()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Cat_PerfilAcademico(), "Catalogos/Leer_Cat_PerfilAcademico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatPuesto")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatPuesto([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatPuesto(bActivo), "Catalogos/Leer_Lista_REDABI_CatPuesto Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatPuesto_Upsert")]
        public async Task<IActionResult> REDABI_CatPuesto_Upsert([FromBody] REDABI_CatPuestoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatPuesto_Upsert(item), "Catalogos/REDABI_CatPuesto_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatUniversidad")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatUniversidad([FromQuery] int? iCveEntidadFederativa = null, [FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatUniversidad(iCveEntidadFederativa, bActivo), "Catalogos/Leer_Lista_REDABI_CatUniversidad Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatUniversidad_Upsert")]
        public async Task<IActionResult> REDABI_CatUniversidad_Upsert([FromBody] REDABI_CatUniversidadDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatUniversidad_Upsert(item), "Catalogos/REDABI_CatUniversidad_Upsert Exitoso");
        }

        [HttpPost]
        [Route("Seed_REDABI_CatUniversidad")]
        public async Task<IActionResult> Seed_REDABI_CatUniversidad()
        {
            return await HandleAsync(async () => await _catalogosService.Seed_REDABI_CatUniversidad(), "Catalogos/Seed_REDABI_CatUniversidad Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatPosesion")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatPosesion([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatPosesion(bActivo), "Catalogos/Leer_Lista_REDABI_CatPosesion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion(bActivo), "Catalogos/Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatEstadoTerreno")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatEstadoTerreno([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatEstadoTerreno(bActivo), "Catalogos/Leer_Lista_REDABI_CatEstadoTerreno Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatTipoCultivo")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatTipoCultivo([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatTipoCultivo(bActivo), "Catalogos/Leer_Lista_REDABI_CatTipoCultivo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCultivoPredominante")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCultivoPredominante([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCultivoPredominante(bActivo), "Catalogos/Leer_Lista_REDABI_CatCultivoPredominante Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatPosesion_Upsert")]
        public async Task<IActionResult> REDABI_CatPosesion_Upsert([FromBody] REDABI_CatPosesionDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatPosesion_Upsert(item), "Catalogos/REDABI_CatPosesion_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatTopoforma")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatTopoforma([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatTopoforma(bActivo), "Catalogos/Leer_Lista_REDABI_CatTopoforma Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatTopoforma_Upsert")]
        public async Task<IActionResult> REDABI_CatTopoforma_Upsert([FromBody] REDABI_CatTopoformaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatTopoforma_Upsert(item), "Catalogos/REDABI_CatTopoforma_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatTipoSuelo")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatTipoSuelo([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatTipoSuelo(bActivo), "Catalogos/Leer_Lista_REDABI_CatTipoSuelo Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatTipoSuelo_Upsert")]
        public async Task<IActionResult> REDABI_CatTipoSuelo_Upsert([FromBody] REDABI_CatTipoSueloDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatTipoSuelo_Upsert(item), "Catalogos/REDABI_CatTipoSuelo_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatHabitoCrecimiento")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatHabitoCrecimiento([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatHabitoCrecimiento(bActivo), "Catalogos/Leer_Lista_REDABI_CatHabitoCrecimiento Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatHabitoCrecimiento_Upsert")]
        public async Task<IActionResult> REDABI_CatHabitoCrecimiento_Upsert([FromBody] REDABI_CatHabitoCrecimientoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatHabitoCrecimiento_Upsert(item), "Catalogos/REDABI_CatHabitoCrecimiento_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_Programa")]
        public async Task<IActionResult> Leer_Lista_REDABI_Programa([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_Programa(bActivo), "Catalogos/Leer_Lista_REDABI_Programa Exitoso");
        }

        [HttpPost]
        [Route("REDABI_Programa_Upsert")]
        public async Task<IActionResult> REDABI_Programa_Upsert([FromBody] REDABI_ProgramaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_Programa_Upsert(item), "Catalogos/REDABI_Programa_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_ProductorPrograma/{iCveProductor:int}")]
        public async Task<IActionResult> Leer_Lista_REDABI_ProductorPrograma([FromRoute] int iCveProductor)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_ProductorPrograma(iCveProductor), "Catalogos/Leer_Lista_REDABI_ProductorPrograma Exitoso");
        }

        [HttpPost]
        [Route("REDABI_ProductorPrograma_Guardar")]
        public async Task<IActionResult> REDABI_ProductorPrograma_Guardar([FromBody] REDABI_ProductorProgramaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_ProductorPrograma_Guardar(item), "Catalogos/REDABI_ProductorPrograma_Guardar Exitoso");
        }

        [HttpDelete]
        [Route("REDABI_ProductorPrograma_Eliminar/{iCveProductor:int}/{iCvePrograma:int}")]
        public async Task<IActionResult> REDABI_ProductorPrograma_Eliminar([FromRoute] int iCveProductor, [FromRoute] int iCvePrograma)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_ProductorPrograma_Eliminar(iCveProductor, iCvePrograma), "Catalogos/REDABI_ProductorPrograma_Eliminar Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatSexo")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatSexo()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatSexo(), "Catalogos/Leer_Lista_REDABI_CatSexo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatGradoAcademico")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatGradoAcademico()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatGradoAcademico(), "Catalogos/Leer_Lista_REDABI_CatGradoAcademico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatEstatusAcademico")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatEstatusAcademico()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatEstatusAcademico(), "Catalogos/Leer_Lista_REDABI_CatEstatusAcademico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatRegimenHidrico")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatRegimenHidrico([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatRegimenHidrico(bActivo), "Catalogos/Leer_Lista_REDABI_CatRegimenHidrico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatEstatusOperacion")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatEstatusOperacion([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatEstatusOperacion(bActivo), "Catalogos/Leer_Lista_REDABI_CatEstatusOperacion Exitoso");
        }

        [HttpGet]
        [Route("Leer_CatEntidadFederativa_Todas")]
        public async Task<IActionResult> Leer_CatEntidadFederativa_Todas()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_CatEntidadFederativa_ListarTodas",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/Leer_CatEntidadFederativa_Todas Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatPagina")]
        public async Task<IActionResult> Leer_MIG_CatPagina()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.MIG_CatPagina_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/Leer_MIG_CatPagina Exitoso");
        }

        [HttpPost]
        [Route("MIG_CatPagina_Upsert")]
        public async Task<IActionResult> MIG_CatPagina_Upsert([FromBody] dynamic payload)
        {
            var (_, _, esNC) = ResolverAmbitoTerritorial();
            if (!esNC)
                return StatusCode(403, new { status = false, msg = "Acceso denegado: solo el Administrador / Nivel Central puede modificar el catálogo de páginas." });

            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                await Dapper.SqlMapper.ExecuteAsync(conn,
                    "dbo.SP_MIG_CatPagina_Upsert",
                    new { 
                        iCvePagina = (int)(payload.iCvePagina ?? 0), 
                        iCveHerramienta = (int)(payload.iCveHerramienta ?? 1), 
                        cRuta = (string)payload.cRuta, 
                        bActivo = (bool)(payload.bActivo ?? true) 
                    },
                    commandType: System.Data.CommandType.StoredProcedure);
                return true;
            }, "Catalogos/MIG_CatPagina_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_RolOperacion")]
        public async Task<IActionResult> Leer_MIG_RolOperacion()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(
                    conn,
                    "dbo.SP_MIG_RolOperacion_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/Leer_MIG_RolOperacion Exitoso");
        }

        [HttpPost]
        [Route("MIG_RolOperacion_Upsert")]
        public async Task<IActionResult> MIG_RolOperacion_Upsert([FromBody] dynamic payload)
        {
            var (_, _, esNC) = ResolverAmbitoTerritorial();
            if (!esNC)
                return StatusCode(403, new { status = false, msg = "Acceso denegado: solo el Administrador / Nivel Central puede modificar operaciones de roles." });

            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                await Dapper.SqlMapper.ExecuteAsync(conn,
                    "dbo.SP_MIG_RolOperacion_Upsert",
                    new { 
                        iCveRolOperacion = (int)(payload.iCveRolOperacion ?? 0),
                        iCveRol = (int)payload.iCveRol,
                        iCvePagina = (int)payload.iCvePagina,
                        bAcceso = (bool)(payload.bAcceso ?? false),
                        bConsulta = (bool)(payload.bConsulta ?? false),
                        bRegistro = (bool)(payload.bRegistro ?? false),
                        bActualizacion = (bool)(payload.bActualizacion ?? false),
                        bObservaciones = (bool)(payload.bObservaciones ?? false),
                        bReportes = (bool)(payload.bReportes ?? false),
                        iCveUsuarioRegistro = ObtenerIdUsuarioActual() ?? 1
                    },
                    commandType: System.Data.CommandType.StoredProcedure);
                return true;
            }, "Catalogos/MIG_RolOperacion_Upsert Exitoso");
        }

        [HttpDelete]
        [Route("Eliminar_MIG_RolOperacion/{id:int}")]
        public async Task<IActionResult> Eliminar_MIG_RolOperacion(int id)
        {
            var (_, _, esNC) = ResolverAmbitoTerritorial();
            if (!esNC)
                return StatusCode(403, new { status = false, msg = "Acceso denegado: solo el Administrador / Nivel Central puede eliminar operaciones de roles." });

            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                await Dapper.SqlMapper.ExecuteAsync(conn,
                    "dbo.SP_MIG_RolOperacion_Eliminar",
                    new { iCveRolOperacion = id },
                    commandType: System.Data.CommandType.StoredProcedure);
                return true;
            }, "Catalogos/Eliminar_MIG_RolOperacion Exitoso");
        }

        [HttpGet]
        [Route("Localidades/{iCveEntidad:int}/{iCveMunicipio:int}")]
        public async Task<IActionResult> GetLocalidades([FromRoute] int iCveEntidad, [FromRoute] int iCveMunicipio)
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                string entStr = iCveEntidad.ToString("D2");
                string munStr = iCveMunicipio.ToString("D3");
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_Cat_Localidades_PorMunicipio",
                    new { CVE_ENT = entStr, CVE_MUN = munStr },
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/Localidades Exitoso");
        }

        [HttpGet]
        [Route("CatColorCalabaza")]
        public async Task<IActionResult> GetCatColorCalabaza()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_REDABI_CatColorCalabaza_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/CatColorCalabaza Exitoso");
        }

        [HttpGet]
        [Route("CatRazaCalabaza")]
        public async Task<IActionResult> GetCatRazaCalabaza()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_REDABI_CatRazaCalabaza_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/CatRazaCalabaza Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatRazaMaiz")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatRazaMaiz([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatRazaMaiz(bActivo), "Catalogos/Leer_Lista_REDABI_CatRazaMaiz Exitoso");
        }

        [HttpGet]
        [Route("CatOtrosCultivos")]
        public async Task<IActionResult> GetCatOtrosCultivos()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_REDABI_CatOtrosCultivos_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/CatOtrosCultivos Exitoso");
        }

        [HttpGet]
        [Route("CatPersonasDependen")]
        public async Task<IActionResult> GetCatPersonasDependen()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_REDABI_CatPersonasDependen_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/CatPersonasDependen Exitoso");
        }

        [HttpGet]
        [Route("CatMesesProduccion")]
        public async Task<IActionResult> GetCatMesesProduccion()
        {
            return await HandleAsync(async () => {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                return await Dapper.SqlMapper.QueryAsync<dynamic>(conn,
                    "dbo.SP_REDABI_CatMesesProduccion_Listar",
                    commandType: System.Data.CommandType.StoredProcedure);
            }, "Catalogos/CatMesesProduccion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_REDABI_CatCicloProductivo")]
        public async Task<IActionResult> Leer_Lista_REDABI_CatCicloProductivo([FromQuery] bool? bActivo = null)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_REDABI_CatCicloProductivo(bActivo), "Catalogos/Leer_Lista_REDABI_CatCicloProductivo Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatEstatusAcademico_Upsert")]
        public async Task<IActionResult> REDABI_CatEstatusAcademico_Upsert([FromBody] REDABI_CatEstatusAcademicoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatEstatusAcademico_Upsert(item), "Catalogos/REDABI_CatEstatusAcademico_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatGradoAcademico_Upsert")]
        public async Task<IActionResult> REDABI_CatGradoAcademico_Upsert([FromBody] REDABI_CatGradoAcademicoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatGradoAcademico_Upsert(item), "Catalogos/REDABI_CatGradoAcademico_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatGrupoIndigena_Upsert")]
        public async Task<IActionResult> REDABI_CatGrupoIndigena_Upsert([FromBody] REDABI_CatGrupoIndigenaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatGrupoIndigena_Upsert(item), "Catalogos/REDABI_CatGrupoIndigena_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatLenguaIndigena_Upsert")]
        public async Task<IActionResult> REDABI_CatLenguaIndigena_Upsert([FromBody] REDABI_CatLenguaIndigenaDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatLenguaIndigena_Upsert(item), "Catalogos/REDABI_CatLenguaIndigena_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatRazaMaiz_Upsert")]
        public async Task<IActionResult> REDABI_CatRazaMaiz_Upsert([FromBody] REDABI_CatRazaMaizDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatRazaMaiz_Upsert(item), "Catalogos/REDABI_CatRazaMaiz_Upsert Exitoso");
        }

        [HttpPost]
        [Route("REDABI_CatSexo_Upsert")]
        public async Task<IActionResult> REDABI_CatSexo_Upsert([FromBody] REDABI_CatSexoDTO item)
        {
            return await HandleAsync(async () => await _catalogosService.REDABI_CatSexo_Upsert(item), "Catalogos/REDABI_CatSexo_Upsert Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_Errores")]
        public async Task<IActionResult> Leer_Lista_Errores()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_Lista_Errores(), "Catalogos/Leer_Lista_Errores Exitoso");
        }

        [HttpGet]
        [Route("Leer_ConfiguracionSistema")]
        public async Task<IActionResult> Leer_ConfiguracionSistema()
        {
            return await HandleAsync(async () => await _catalogosService.Leer_ConfiguracionSistema(), "Catalogos/Leer_ConfiguracionSistema Exitoso");
        }

        [HttpGet]
        [Route("Leer_ConfiguracionSistema_PorClave/{cClave}")]
        public async Task<IActionResult> Leer_ConfiguracionSistema_PorClave([FromRoute] string cClave)
        {
            return await HandleAsync(async () => await _catalogosService.Leer_ConfiguracionSistema_PorClave(cClave), "Catalogos/Leer_ConfiguracionSistema_PorClave Exitoso");
        }

        [HttpPost]
        [Route("Guardar_ConfiguracionSistema")]
        public async Task<IActionResult> Guardar_ConfiguracionSistema([FromBody] REDABI_ConfiguracionSistemaDTO item)
        {
            var idUsuario = ObtenerIdUsuarioLogueado();
            return await HandleAsync(async () => await _catalogosService.Guardar_ConfiguracionSistema(item, idUsuario), "Catalogos/Guardar_ConfiguracionSistema Exitoso");
        }
    }
}
