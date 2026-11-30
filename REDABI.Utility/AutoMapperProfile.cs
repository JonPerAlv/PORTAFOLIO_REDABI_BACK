using AutoMapper;
using REDABI.DTO;
using REDABI.Model;

namespace REDABI.Utility
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<MIG_Usuarios, MIG_UsuariosDTO>().ReverseMap();
            CreateMap<MIG_Usuarios, MIG_UsuariosLoginDTO>().ReverseMap();
            CreateMap<MIG_Usuarios, CambioPasswordDTO>().ReverseMap();
            CreateMap<MIG_UsuariosAcceso, MIG_UsuariosAccesoDTO>().ReverseMap();
            CreateMap<MIG_UsuariosAccesoDTO, MIG_UsuariosLoginDTO>().ReverseMap();
            CreateMap<MIG_UsuariosAccesoDTO, V_UsuarioRolDetalle>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, MIG_UsuariosAccesoDTO>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, V_UsuarioRolDetalleDTO>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, MIG_UsuariosLoginDTO>().ReverseMap();

            CreateMap<MIG_CatRol, MIG_CatRolDTO>().ReverseMap();
            CreateMap<MIG_RolOperacion, MIG_RolOperacionDTO>().ReverseMap();
            CreateMap<V_MIG_RolPaginaPermisos, V_MIG_RolPaginaPermisosDTO>().ReverseMap();

            CreateMap<CatEntidadFederativa, CatEntidadFederativaDTO>().ReverseMap();
            CreateMap<CatMunicipio, CatMunicipioDTO>().ReverseMap();
            CreateMap<Cat_PerfilAcademico, Cat_PerfilAcademicoDTO>().ReverseMap();

            CreateMap<V_DatosTecnico, V_DatosTecnicoDTO>().ReverseMap();

            CreateMap<MIG_UsuariosListaDTO, V_UsuarioRolDetalleDTO>()
                .ForMember(dest => dest.cDescRol, opt => opt.MapFrom(src => src.NombreRol))
                .ReverseMap();

            // Auto-generated mappings for models lacking DTO counterparts
            CreateMap<MIG_CatEstatusPage, MIG_CatEstatusPageDTO>().ReverseMap();
            CreateMap<MIG_CatEstatusRol, MIG_CatEstatusRolDTO>().ReverseMap();
            CreateMap<MIG_CatEstatusUsuario, MIG_CatEstatusUsuarioDTO>().ReverseMap();
            CreateMap<MIG_CatHerramientum, MIG_CatHerramientumDTO>().ReverseMap();
            CreateMap<MIG_CatPagina, MIG_CatPaginaDTO>().ReverseMap();
            CreateMap<MIG_EstatusPage, MIG_EstatusPageDTO>().ReverseMap();
            CreateMap<MIG_Usuario, MIG_UsuarioDTO>().ReverseMap();
            CreateMap<MIG_UsuariosDetalle, MIG_UsuariosDetalleDTO>().ReverseMap();
            CreateMap<REDABI_BitacoraAcceso, REDABI_BitacoraAccesoDTO>().ReverseMap();
            CreateMap<REDABI_BitacoraMunicipio, REDABI_BitacoraMunicipioDTO>().ReverseMap();
            CreateMap<REDABI_CatCicloProductivo, REDABI_CatCicloProductivoDTO>().ReverseMap();
            CreateMap<REDABI_CatEstatusOperacion, REDABI_CatEstatusOperacionDTO>().ReverseMap();
            CreateMap<REDABI_CatRegimenAgrario, REDABI_CatRegimenAgrarioDTO>().ReverseMap();
            CreateMap<REDABI_CatRegimenHidrico, REDABI_CatRegimenHidricoDTO>().ReverseMap();
            CreateMap<REDABI_ComunidadesMilpera, REDABI_ComunidadesMilperaDTO>().ReverseMap();
            CreateMap<REDABI_Aviso, REDABI_AvisoDTO>().ReverseMap();
            CreateMap<REDABI_HistorialMigracione, REDABI_HistorialMigracioneDTO>().ReverseMap();
            CreateMap<REDABI_HistorialMigracionProductor, REDABI_HistorialMigracionProductorDTO>().ReverseMap();
            CreateMap<REDABI_IntentosFallido, REDABI_IntentosFallidoDTO>().ReverseMap();
            CreateMap<REDABI_ModulosInnovacion, REDABI_ModulosInnovacionDTO>().ReverseMap();
            CreateMap<REDABI_Parcela, REDABI_ParcelaDTO>().ReverseMap();
            CreateMap<REDABI_CatPosesion, REDABI_CatPosesionDTO>().ReverseMap();
            CreateMap<REDABI_CatInstrumentoAcreditaPosesion, REDABI_CatInstrumentoAcreditaPosesionDTO>().ReverseMap();
            CreateMap<REDABI_CatEstadoTerreno, REDABI_CatEstadoTerrenoDTO>().ReverseMap();
            CreateMap<REDABI_CatTipoCultivo, REDABI_CatTipoCultivoDTO>().ReverseMap();
            CreateMap<REDABI_CatCultivoPredominante, REDABI_CatCultivoPredominanteDTO>().ReverseMap();
            CreateMap<REDABI_CatTopoforma, REDABI_CatTopoformaDTO>().ReverseMap();
            CreateMap<REDABI_CatTipoSuelo, REDABI_CatTipoSueloDTO>().ReverseMap();
            CreateMap<REDABI_CatHabitoCrecimiento, REDABI_CatHabitoCrecimientoDTO>().ReverseMap();
            CreateMap<REDABI_Programa, REDABI_ProgramaDTO>().ReverseMap();
            CreateMap<REDABI_ProductorPrograma, REDABI_ProductorProgramaDTO>().ReverseMap();
            CreateMap<REDABI_Parcelas_CultivosAsociado, REDABI_Parcelas_CultivosAsociadoDTO>().ReverseMap();
            CreateMap<REDABI_Parcelas_Variedade, REDABI_Parcelas_VariedadeDTO>().ReverseMap();
            CreateMap<REDABI_PeriodosCaptura, REDABI_PeriodosCapturaDTO>().ReverseMap();
            CreateMap<REDABI_Productor, REDABI_ProductorDTO>().ReverseMap();
            CreateMap<REDABI_Tecnico_UbicacionesAdicionale, REDABI_Tecnico_UbicacionesAdicionaleDTO>().ReverseMap();
            CreateMap<REDABI_Tecnico_Verificacion, REDABI_Tecnico_VerificacionDTO>().ReverseMap();
            CreateMap<V_MIG_RolPaginaPermiso, V_MIG_RolPaginaPermisoDTO>().ReverseMap();

            // Dashboard keyless models
            CreateMap<REDABI_DashboardConteos, REDABI_DashboardConteosDTO>().ReverseMap();
            CreateMap<REDABI_DashboardGeneral, REDABI_DashboardGeneralDTO>().ReverseMap();
            CreateMap<REDABI_DashboardDetalle, REDABI_DashboardDetalleDTO>().ReverseMap();
            CreateMap<REDABI_DashboardDetalleTecnicos, REDABI_DashboardDetalleTecnicosDTO>().ReverseMap();

            // Missing catalog mappings
            CreateMap<REDABI_CatCargoTecnico, REDABI_CatCargoTecnicoDTO>().ReverseMap();
            CreateMap<REDABI_CatPuesto, REDABI_CatPuestoDTO>().ReverseMap();
            CreateMap<REDABI_CatUniversidad, REDABI_CatUniversidadDTO>().ReverseMap();
            CreateMap<REDABI_CatRazaMaiz, REDABI_CatRazaMaizDTO>().ReverseMap();
            CreateMap<REDABI_CatEstatusAcademico, REDABI_CatEstatusAcademicoDTO>().ReverseMap();
            CreateMap<REDABI_CatGradoAcademico, REDABI_CatGradoAcademicoDTO>().ReverseMap();
            CreateMap<REDABI_CatGrupoIndigena, REDABI_CatGrupoIndigenaDTO>().ReverseMap();
            CreateMap<REDABI_CatLenguaIndigena, REDABI_CatLenguaIndigenaDTO>().ReverseMap();
            CreateMap<REDABI_CatSexo, REDABI_CatSexoDTO>().ReverseMap();
        }
    }
}
