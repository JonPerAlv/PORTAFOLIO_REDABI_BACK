using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IProductorService
    {
        Task<List<REDABI_ProductorDTO>> Lista(int? iCveTecnico = null, int? iCveComunidad = null, bool bActivo = true);
        Task<REDABI_ProductorDTO> Crear(REDABI_ProductorDTO modelo);
        Task<bool> Editar(REDABI_ProductorDTO modelo);
        Task<bool> Eliminar(int iCveProductor, int iCveUsuarioBaja, string? cMotivo = null);
        Task<bool> Reincorporar(int iCveProductor, int iCveUsuario, string cMotivo);
        Task<bool> MigrarProductores(int iCveTecnicoOrigen, int iCveTecnicoDestino, int iCveUsuario, string motivo);
        Task<List<REDABI_PeriodosCapturaDTO>> ListaPeriodos();
        Task<bool> GestionarPeriodo(REDABI_PeriodosCapturaDTO modelo);
        Task<bool> EsPeriodoCapturaValido();
        Task<int> ObtenerConteoProductoresPorTecnico(int iCveTecnico);
        Task<int> AsignarFolioAnexo(int iCveProductor);
        Task<REDABI_ProductorDTO?> ObtenerPorId(int iCveProductor);
        Task<bool> MarcarExpedienteCompleto(int iCveProductor, bool bCompleto);
        Task<byte[]> GenerarAnexoWord(int iCveProductor);
        Task<byte[]> GenerarAnexoExcel(int iCveProductor);
        Task<byte[]> GenerarConstanciaPdf(int iCveProductor);        
    }
}
