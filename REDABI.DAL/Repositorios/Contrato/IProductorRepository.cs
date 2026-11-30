using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IProductorRepository
    {
        Task<List<REDABI_ProductorDTO>> Lista(int? iCveTecnico = null, int? iCveComunidad = null, bool bActivo = true);
        Task<int> GuardarProductor(REDABI_ProductorDTO modelo);
        Task<bool> EliminarProductor(int iCveProductor, int iCveUsuarioBaja, string? cMotivo = null);
        Task<bool> ReincorporarProductor(int iCveProductor, int iCveUsuario, string cMotivo);
        Task<bool> MigrarProductores(int iCveTecnicoOrigen, int iCveTecnicoDestino, int iCveUsuario, string motivo);
        Task<List<REDABI_PeriodosCapturaDTO>> ListaPeriodos();
        Task<bool> GestionarPeriodo(REDABI_PeriodosCapturaDTO modelo);
        Task<bool> EsPeriodoCapturaValido();
        Task<int> ObtenerConteoProductoresPorTecnico(int iCveTecnico);
        Task<int> AsignarFolioAnexo(int iCveProductor);
        Task<REDABI_ProductorDTO?> ObtenerPorId(int iCveProductor);
        Task<bool> MarcarExpedienteCompleto(int iCveProductor, bool bCompleto);
    }
}
