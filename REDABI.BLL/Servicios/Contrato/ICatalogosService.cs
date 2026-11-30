using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface ICatalogosService
    {
        Task<List<REDABI_CatRegionEntidadDTO>> Leer_Lista_REDABI_CatRegionEntidad(int iCveEntidadFederativa);
        Task<List<REDABI_CatCargoTecnicoDTO>> Leer_Lista_REDABI_CatCargoTecnico(bool? bActivo = null);
        Task<List<REDABI_CatCategoriaCultivoDTO>> Leer_Lista_REDABI_CatCategoriaCultivo(bool? bActivo = null);
        Task<List<REDABI_CatGrupoIndigenaDTO>> Leer_Lista_REDABI_CatGrupoIndigena();
        Task<List<REDABI_CatLenguaIndigenaDTO>> Leer_Lista_REDABI_CatLenguaIndigena();
        Task<List<REDABI_CatCultivoSistemaDTO>> Leer_Lista_REDABI_CatCultivoSistema(int iCveCategoriaCultivo);
        Task<List<REDABI_CatCultivoSistemaDTO>> Leer_Lista_REDABI_CatCultivoSistemaCompleto();

        // CRUD
        Task<bool> REDABI_CatCargoTecnico_Upsert(REDABI_CatCargoTecnicoDTO item);
        Task<bool> REDABI_CatCategoriaCultivo_Upsert(REDABI_CatCategoriaCultivoDTO item);
        Task<bool> REDABI_CatCultivoSistema_Upsert(REDABI_CatCultivoSistemaDTO item);
        Task<bool> REDABI_CatPerfilAcademico_Upsert(Cat_PerfilAcademicoDTO item);
        Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico();
        
        Task<List<REDABI_CatPuestoDTO>> Leer_Lista_REDABI_CatPuesto(bool? bActivo = null);
        Task<bool> REDABI_CatPuesto_Upsert(REDABI_CatPuestoDTO item);
        
        Task<List<REDABI_CatUniversidadDTO>> Leer_Lista_REDABI_CatUniversidad(int? iCveEntidadFederativa = null, bool? bActivo = null);
        Task<bool> REDABI_CatUniversidad_Upsert(REDABI_CatUniversidadDTO item);
        Task<bool> Seed_REDABI_CatUniversidad();

        // Nuevos catálogos
        Task<List<REDABI_CatPosesionDTO>> Leer_Lista_REDABI_CatPosesion(bool? bActivo = null);
        Task<List<REDABI_CatInstrumentoAcreditaPosesionDTO>> Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion(bool? bActivo = null);
        Task<List<REDABI_CatEstadoTerrenoDTO>> Leer_Lista_REDABI_CatEstadoTerreno(bool? bActivo = null);
        Task<List<REDABI_CatTipoCultivoDTO>> Leer_Lista_REDABI_CatTipoCultivo(bool? bActivo = null);
        Task<List<REDABI_CatCultivoPredominanteDTO>> Leer_Lista_REDABI_CatCultivoPredominante(bool? bActivo = null);
        Task<bool> REDABI_CatPosesion_Upsert(REDABI_CatPosesionDTO item);
        Task<List<REDABI_CatTopoformaDTO>> Leer_Lista_REDABI_CatTopoforma(bool? bActivo = null);
        Task<bool> REDABI_CatTopoforma_Upsert(REDABI_CatTopoformaDTO item);
        Task<List<REDABI_CatTipoSueloDTO>> Leer_Lista_REDABI_CatTipoSuelo(bool? bActivo = null);
        Task<bool> REDABI_CatTipoSuelo_Upsert(REDABI_CatTipoSueloDTO item);
        Task<List<REDABI_CatHabitoCrecimientoDTO>> Leer_Lista_REDABI_CatHabitoCrecimiento(bool? bActivo = null);
        Task<bool> REDABI_CatHabitoCrecimiento_Upsert(REDABI_CatHabitoCrecimientoDTO item);
        
        Task<List<REDABI_CatRazaMaizDTO>> Leer_Lista_REDABI_CatRazaMaiz(bool? bActivo = null);
        
        Task<List<REDABI_ProgramaDTO>> Leer_Lista_REDABI_Programa(bool? bActivo = null);
        Task<bool> REDABI_Programa_Upsert(REDABI_ProgramaDTO item);
        Task<List<REDABI_ProductorProgramaDTO>> Leer_Lista_REDABI_ProductorPrograma(int iCveProductor);
        Task<bool> REDABI_ProductorPrograma_Guardar(REDABI_ProductorProgramaDTO item);
        Task<bool> REDABI_ProductorPrograma_Eliminar(int iCveProductor, int iCvePrograma);

        Task<List<REDABI_CatRegimenHidricoDTO>> Leer_Lista_REDABI_CatRegimenHidrico(bool? bActivo = null);
        Task<List<REDABI_CatEstatusOperacionDTO>> Leer_Lista_REDABI_CatEstatusOperacion(bool? bActivo = null);

        // Catálogos compartidos (también en TecnicosController)
        Task<List<REDABI_CatSexoDTO>> Leer_Lista_REDABI_CatSexo();
        Task<List<REDABI_CatGradoAcademicoDTO>> Leer_Lista_REDABI_CatGradoAcademico();
        Task<List<REDABI_CatEstatusAcademicoDTO>> Leer_Lista_REDABI_CatEstatusAcademico();
        Task<List<REDABI_CatCicloProductivoDTO>> Leer_Lista_REDABI_CatCicloProductivo(bool? bActivo = null);

        Task<bool> REDABI_CatEstatusAcademico_Upsert(REDABI_CatEstatusAcademicoDTO item);
        Task<bool> REDABI_CatGradoAcademico_Upsert(REDABI_CatGradoAcademicoDTO item);
        Task<bool> REDABI_CatGrupoIndigena_Upsert(REDABI_CatGrupoIndigenaDTO item);
        Task<bool> REDABI_CatLenguaIndigena_Upsert(REDABI_CatLenguaIndigenaDTO item);
        Task<bool> REDABI_CatRazaMaiz_Upsert(REDABI_CatRazaMaizDTO item);
        Task<bool> REDABI_CatSexo_Upsert(REDABI_CatSexoDTO item);

        Task<List<dynamic>> Leer_Lista_Errores();

        // Configuraciones Dinámicas del Sistema
        Task<List<REDABI_ConfiguracionSistemaDTO>> Leer_ConfiguracionSistema();
        Task<REDABI_ConfiguracionSistemaDTO?> Leer_ConfiguracionSistema_PorClave(string cClave);
        Task<bool> Guardar_ConfiguracionSistema(REDABI_ConfiguracionSistemaDTO item, int? iCveUsuario = null);
    }
}
