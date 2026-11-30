using REDABI.DTO;
using REDABI.Model;
using System.Data;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IREDABI_Repository
    {
        Task<int> REDABI_ADD_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> REDABI_Editar_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<List<V_DatosTecnicoDTO>?> REDABI_Leer_Lista_V_DatosTecnico(REDABI_TecnicoDTO item);
        Task<List<V_DatosTecnico_ConteosDTO>?> REDABI_Leer_Lista_V_DatosTecnico_Conteos(REDABI_TecnicoDTO item);
        Task<bool> REDABI_ValidarTecnico(REDABI_TecnicoDTO item);
        Task<bool> REDABI_Actualizar_EstatusTecnico(V_DatosTecnicoDTO item);
        Task<bool> REDABI_DarDeBajaTecnico(REDABI_TecnicoDTO item);
        Task<bool> REDABI_ReincorporarTecnico(REDABI_TecnicoDTO item);
        Task<List<REDABI_TecnicoEntidadMunicipioSecundarioDTO>?> REDABI_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico);
        Task<int> REDABI_InsertTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> REDABI_UpdateTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> REDABI_DeleteTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico);
        Task<List<REDABI_CatRegionEntidadDTO>> REDABI_Leer_Lista_CatRegionEntidad(int iCveEntidadFederativa);
        Task<List<REDABI_CatCargoTecnicoDTO>> REDABI_Leer_Lista_CatCargoTecnico(bool? bActivo = null);
        Task<List<REDABI_CatCategoriaCultivoDTO>> REDABI_Leer_Lista_CatCategoriaCultivo(bool? bActivo = null);
        Task<List<REDABI_CatGrupoIndigenaDTO>> REDABI_Leer_Lista_CatGrupoIndigena();
        Task<List<REDABI_CatLenguaIndigenaDTO>> REDABI_Leer_Lista_CatLenguaIndigena();
        Task<List<REDABI_CatCultivoSistemaDTO>> REDABI_Leer_Lista_CatCultivoSistema(int iCveCategoriaCultivo);
        Task<List<REDABI_CatCultivoSistemaDTO>> REDABI_Leer_Lista_CatCultivoSistemaCompleto();
        Task<List<CatEntidadFederativaDTO>?> Leer_CatEntidadFederativa();
        Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa);
        Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico();
        Task<List<REDABI_CatSexoDTO>> REDABI_Leer_Lista_CatSexo();
        Task<List<REDABI_CatGradoAcademicoDTO>> REDABI_Leer_Lista_CatGradoAcademico();
        Task<List<REDABI_CatEstatusAcademicoDTO>> REDABI_Leer_Lista_CatEstatusAcademico();
        Task<List<REDABI_CatCicloProductivoDTO>> REDABI_Leer_Lista_CatCicloProductivo(bool? bActivo = null);

        // CRUD Catálogos
        Task<bool> REDABI_CatCargoTecnico_Upsert(REDABI_CatCargoTecnicoDTO item);
        Task<bool> REDABI_CatCategoriaCultivo_Upsert(REDABI_CatCategoriaCultivoDTO item);
        Task<bool> REDABI_CatCultivoSistema_Upsert(REDABI_CatCultivoSistemaDTO item);
        Task<bool> REDABI_CatPerfilAcademico_Upsert(Cat_PerfilAcademicoDTO item);
        
        Task<List<REDABI_CatPuestoDTO>> REDABI_Leer_Lista_CatPuesto(bool? bActivo = null);
        Task<bool> REDABI_CatPuesto_Upsert(REDABI_CatPuestoDTO item);
        
        Task<List<REDABI_CatUniversidadDTO>> REDABI_Leer_Lista_CatUniversidad(int? iCveEntidadFederativa = null, bool? bActivo = null);
        Task<bool> REDABI_CatUniversidad_Upsert(REDABI_CatUniversidadDTO item);
        Task<bool> REDABI_SeedUniversidades(string csvPath);
        
        // Ubicaciones Adicionales
        Task<List<REDABI_Tecnico_UbicacionAdicionalDTO>> REDABI_Leer_Lista_UbicacionesAdicionales(int iCveTecnico);
        Task<bool> REDABI_Upsert_UbicacionAdicional(REDABI_Tecnico_UbicacionAdicionalDTO item);
        Task<bool> REDABI_Eliminar_UbicacionAdicional(int iCveTecnicoUbicacion);

        // Dashboard (stored procedures)
        Task<REDABI_DashboardGeneralDTO?> REDABI_Inicio_DashboardGeneral(int? iCveEntidadFederativa);
        Task<List<REDABI_DashboardDetalleDTO>> REDABI_Inicio_DashboardDetalle(int? iCveEntidadFederativa);
        Task<List<REDABI_DashboardDetalleTecnicosDTO>> REDABI_Inicio_DashboardDetalleTecnicos(int iCveEntidadFederativa);
        Task<REDABI_DashboardConteosReportesDTO?> REDABI_Inicio_ConteosReportes(int? iCveEntidadFederativa);
        Task<List<List<dynamic>>> REDABI_Inicio_Reporte(string cProcedimiento, int? iCveEntidadFederativa);

        // Productor / Dashboard conteos
        Task<REDABI_DashboardConteosDTO?> REDABI_Dashboard_Conteos_Nacionales();
        Task<int> REDABI_GuardarProductor(REDABI_Productor item);
        Task<List<dynamic>> Leer_Lista_Errores();

        // Configuraciones Dinámicas del Sistema
        Task<List<REDABI_ConfiguracionSistemaDTO>> REDABI_ConfiguracionSistema_Listar();
        Task<REDABI_ConfiguracionSistemaDTO?> REDABI_ConfiguracionSistema_ObtenerPorClave(string cClave);
        Task<bool> REDABI_ConfiguracionSistema_Upsert(REDABI_ConfiguracionSistemaDTO item, int? iCveUsuario = null);
    }
}


