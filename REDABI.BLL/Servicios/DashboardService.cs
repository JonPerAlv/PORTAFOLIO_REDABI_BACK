using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class DashboardService : IDashboardService
    {
        private readonly IREDABI_Repository _repo;

        public DashboardService(IREDABI_Repository repo)
        {
            _repo = repo;
        }

        public async Task<REDABI_DashboardGeneralDTO> ObtenerDashboardGeneral(int? iCveEntidadFederativa = null)
        {
            var result = await _repo.REDABI_Inicio_DashboardGeneral(iCveEntidadFederativa);
            return result ?? new REDABI_DashboardGeneralDTO();
        }

        public async Task<List<REDABI_DashboardDetalleDTO>> ObtenerDashboardDetalle(int? iCveEntidadFederativa = null)
        {
            return await _repo.REDABI_Inicio_DashboardDetalle(iCveEntidadFederativa);
        }

        public async Task<List<REDABI_DashboardDetalleTecnicosDTO>> ObtenerDashboardDetalleTecnicos(int iCveEntidadFederativa)
        {
            return await _repo.REDABI_Inicio_DashboardDetalleTecnicos(iCveEntidadFederativa);
        }

        public async Task<REDABI_DashboardConteosDTO> ObtenerConteosDashboardNC()
        {
            var result = await _repo.REDABI_Dashboard_Conteos_Nacionales();
            return result ?? new REDABI_DashboardConteosDTO();
        }

        // ponytail: caché en memoria del proceso, por entidad (0 = país); se pierde al reciclar
        // el pool. El SP tarda ~55 s nacional y el inicio lo pide cada vez que se abre.
        private static readonly ConcurrentDictionary<int, (DateTime dCalculo, REDABI_DashboardConteosReportesDTO conteos)> _conteosReportes = new();
        private static readonly TimeSpan _vigenciaConteos = TimeSpan.FromMinutes(15);

        public async Task<REDABI_DashboardConteosReportesDTO> ObtenerConteosReportes(int? iCveEntidadFederativa = null)
        {
            var clave = iCveEntidadFederativa ?? 0;
            if (_conteosReportes.TryGetValue(clave, out var guardado) && DateTime.Now - guardado.dCalculo < _vigenciaConteos)
            {
                return guardado.conteos;
            }
            var conteos = await _repo.REDABI_Inicio_ConteosReportes(iCveEntidadFederativa) ?? new REDABI_DashboardConteosReportesDTO();
            _conteosReportes[clave] = (DateTime.Now, conteos);
            return conteos;
        }

        // Solo estos procedimientos: el nombre nunca viene del request.
        private static readonly Dictionary<string, string> _reportes = new()
        {
            ["TARJETAS"] = "dbo.REDABI_Inicio_Reporte_Tarjetas",
            ["COMITES"] = "dbo.REDABI_Inicio_Reporte_Comites",
            ["MENOS10"] = "dbo.REDABI_Inicio_Reporte_Menos10"
        };

        public async Task<List<List<dynamic>>> ObtenerReporte(string cReporte, int? iCveEntidadFederativa = null)
        {
            if (!_reportes.TryGetValue(cReporte?.ToUpperInvariant() ?? "", out var cProcedimiento))
            {
                throw new Exception("Reporte no reconocido.");
            }
            return await _repo.REDABI_Inicio_Reporte(cProcedimiento, iCveEntidadFederativa);
        }
    }
}
