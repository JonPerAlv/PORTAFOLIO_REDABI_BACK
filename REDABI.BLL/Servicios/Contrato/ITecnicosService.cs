using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface ITecnicosService
    {
        Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico);
        Task<List<V_DatosTecnicoDTO>?> REDABI_Leer_Lista_V_DatosTecnico(REDABI_TecnicoDTO item);
        Task<List<V_DatosTecnico_ConteosDTO>?> REDABI_Leer_Lista_V_DatosTecnico_Conteos(REDABI_TecnicoDTO item);
        Task<int> REDABI_ADD_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> REDABI_Editar_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> REDABI_ValidarTecnico(REDABI_TecnicoDTO item);
        Task<bool> REDABI_Actualizar_EstatusTecnico(List<V_DatosTecnicoDTO> items);
        Task<bool> REDABI_DarDeBajaTecnico(REDABI_TecnicoDTO item);
        Task<bool> REDABI_ReincorporarTecnico(REDABI_TecnicoDTO item);
        Task<List<REDABI_TecnicoEntidadMunicipioSecundarioDTO>?> REDABI_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico);
        Task<int> REDABI_InsertTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> REDABI_UpdateTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> REDABI_DeleteTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto);

        Task<List<REDABI_Tecnico_UbicacionAdicionalDTO>> REDABI_Leer_Lista_UbicacionesAdicionales(int iCveTecnico);
        Task<bool> REDABI_Upsert_UbicacionAdicional(REDABI_Tecnico_UbicacionAdicionalDTO item);
        Task<bool> REDABI_Eliminar_UbicacionAdicional(int iCveTecnicoUbicacion);
        
        // Catálogos nuevos
        Task<List<REDABI_CatSexoDTO>> REDABI_Leer_Lista_CatSexo();
        Task<List<REDABI_CatGradoAcademicoDTO>> REDABI_Leer_Lista_CatGradoAcademico();
        Task<List<REDABI_CatEstatusAcademicoDTO>> REDABI_Leer_Lista_CatEstatusAcademico();
        Task<bool> REDABI_EnviarCorreoInscripcion(List<int> iCveTecnicos);
    }
}

