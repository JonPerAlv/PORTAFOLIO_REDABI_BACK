using REDABI.DTO;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IReportes_Repository
    {
        Task<List<REDABI_CatReporteDTO>> GetReportesAsync();
        Task<List<REDABI_CatReporteCompartidoDTO>> GetReportesCompartidosAsync();
        Task<List<dynamic>> ExecuteReportAsync(string spName, int? iCveEntidadFederativa = null);
        Task<byte[]> ExportarReporteCsvBytesAsync(string spName, int? iCveEntidadFederativa = null, int? iCveTecnico = null, int? iCveMunicipio = null, string? cCveComunidad = null, int? filtroExpedienteCompleto = null, bool enmascararDatosSensibles = false);
    }
}
