using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class ReporteService : IReporteService
    {
        private readonly IReportes_Repository _reportesRepository;

        public ReporteService(IReportes_Repository reportesRepository)
        {
            _reportesRepository = reportesRepository;
        }

        public async Task<List<REDABI_CatReporteDTO>> GetReportesAsync()
        {
            return await _reportesRepository.GetReportesAsync();
        }

        public async Task<List<REDABI_CatReporteCompartidoDTO>> GetReportesCompartidosAsync()
        {
            return await _reportesRepository.GetReportesCompartidosAsync();
        }

        public async Task<List<dynamic>> ExecuteReportAsync(string spName, int? iCveEntidadFederativa = null)
        {
            return await _reportesRepository.ExecuteReportAsync(spName, iCveEntidadFederativa);
        }

        public async Task<byte[]> ExportarReporteCsvBytesAsync(string spName, int? iCveEntidadFederativa = null,  int? iCveTecnico = null, int? iCveMunicipio = null, string? cCveComunidad = null, int? filtroExpedienteCompleto = null, bool enmascararDatosSensibles = false)
        {
            return await _reportesRepository.ExportarReporteCsvBytesAsync(spName, iCveEntidadFederativa, iCveTecnico, iCveMunicipio, cCveComunidad, filtroExpedienteCompleto, enmascararDatosSensibles);
        }
    }
}
