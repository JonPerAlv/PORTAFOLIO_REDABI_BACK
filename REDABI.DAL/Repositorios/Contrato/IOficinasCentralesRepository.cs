using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IOficinasCentralesRepository
    {
        Task<List<REDABI_OCResumenDTO>> ObtenerResumen(int? idEntidad);
        Task<List<REDABI_OCTendenciaDTO>> ObtenerTendencia(int? idEntidad, int iDias);
        Task<List<REDABI_OCEmbudoDTO>> ObtenerEmbudo(int? idEntidad);
        Task<REDABI_OCTecnicosDTO> ObtenerTecnicos(int? idEntidad, int iPagina, int iTamPagina, string? cBusqueda, int? iGrupoAvance, int? iNivelActividad, string? cOrden);
        Task<List<REDABI_OCTecnicosDistribucionDTO>> ObtenerTecnicosDistribucion(int? idEntidad);
        Task<List<REDABI_OCRevisionEtapaDTO>> ObtenerRevisionesEtapas(int? idEntidad);
        Task<List<REDABI_OCEnCorreccionDTO>> ObtenerEnCorreccion(int? idEntidad);
        Task<List<REDABI_OCConfigDTO>> ObtenerConfig();
        Task<REDABI_OCActualizarDTO> Actualizar(int? idEntidad, int idUsuario);
    }
}
