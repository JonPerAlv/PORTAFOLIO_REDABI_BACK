using System.Collections.Generic;
using System.Threading.Tasks;
using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IDashboardService
    {
        Task<REDABI_DashboardGeneralDTO> ObtenerDashboardGeneral(int? iCveEntidadFederativa = null);
        Task<List<REDABI_DashboardDetalleDTO>> ObtenerDashboardDetalle(int? iCveEntidadFederativa = null);
        Task<List<REDABI_DashboardDetalleTecnicosDTO>> ObtenerDashboardDetalleTecnicos(int iCveEntidadFederativa);
        Task<REDABI_DashboardConteosDTO> ObtenerConteosDashboardNC();
        Task<REDABI_DashboardConteosReportesDTO> ObtenerConteosReportes(int? iCveEntidadFederativa = null);
        Task<List<List<dynamic>>> ObtenerReporte(string cReporte, int? iCveEntidadFederativa = null);
    }
}
