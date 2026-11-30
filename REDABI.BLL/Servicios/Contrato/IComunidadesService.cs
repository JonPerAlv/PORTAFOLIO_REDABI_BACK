using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IComunidadesService
    {
        Task<List<REDABI_ComunidadesMilperaDTO>> Lista(int? iCveTecnico = null, bool bActivo = true);
        Task<REDABI_ComunidadesMilperaDTO?> Detalle(int id);
        Task<REDABI_ComunidadesMilperaDTO> Crear(REDABI_ComunidadesMilperaDTO modelo);
        Task<bool> Editar(REDABI_ComunidadesMilperaDTO modelo, string? ip = null, string? userAgent = null);
        Task<bool> Eliminar(int id, int usuarioBaja, string? ip = null, string? userAgent = null);
        Task<bool> Reactivar(int id, int? idUsuario = null);
        Task<REDABI_ComunidadCaracteristicasDTO> ObtenerCaracteristicas(int idComunidad);
        Task<string> ObtenerSiguienteClave(int entidad, int municipio, string localidad);
        Task<bool> MarcarExpedienteCompleto(int iCveComunidad, bool bCompleto);
        Task<byte[]> GenerarActaComiteWord(int idComunidad);
        Task<byte[]> GenerarActaComitePdf(int idComunidad);
        Task<byte[]> GenerarValidacionTerritorialParcelaAnexoIII(int iCveParcela);
        Task<byte[]> GenerarValidacionTerritorialParcelaAnexoIIIPdf(int iCveParcela);
        Task<byte[]> GenerarConvenioConcertacionAnexoVII(int idComunidad);
        Task<byte[]> GenerarConvenioConcertacionAnexoVIIPdf(int idComunidad);
        Task<REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO?> ObtenerDatosAnexoVII(int idComunidad);
        Task<bool> GuardarAnexoVII(REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO modelo);
        Task<List<REDABI_ParcelaProductorComunidadDTO>> ObtenerParcelasProductoresComunidad(int iCveComunidad);
        Task<byte[]> GenerarAnexoII(int iCveProductor, int iCveComunidad);
        Task<byte[]> GenerarAnexoXVII(int iCveProductor);
        Task<byte[]> GenerarAnexoXVIII(int iCveProductor);
        Task<byte[]> GenerarAnexoVII(int iCveProductor, int iCveComunidad);
        Task<bool> TransferirComunidad(REDABI_TransferirComunidadDTO dto);
        Task<REDABI_ElegibilidadTarjetaDTO> ValidarElegibilidadTarjeta(int iCveComunidad);
        Task<bool> GuardarDatosComiteTitular(REDABI_GuardarComiteTitularDTO modelo);
        Task<List<REDABI_SembrandoVidaProductorDTO>> ListaSembrandoVida(int iCveComunidad);
        Task<bool> DeclararSembrandoVida(int iCveComunidad, int iCveUsuario, List<int> iCveProductoresSembrandoVida);
        Task<bool> DeclararSiSembrandoVida(int iCveProductor, int iCveUsuario);
        Task<List<REDABI_SembrandoVida_CartaListaDTO>> ObtenerCartasSembrandoVidaLista(int iCveUsuario);
        Task<byte[]> GenerarCartasSembrandoVida(int iCveUsuario, List<int> iCveProductores, DateTime dFecha);
    }
}
