using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IComunidadesRepository
    {
        Task<List<REDABI_ComunidadesMilperaDTO>> Lista(int? iCveTecnico = null, bool bActivo = true);
        Task<REDABI_ComunidadesMilperaDTO?> Detalle(int id);
        Task<REDABI_ComunidadesMilperaDTO> Crear(REDABI_ComunidadesMilperaDTO modelo);
        Task<bool> Editar(REDABI_ComunidadesMilperaDTO modelo, string? ip = null, string? userAgent = null);
        Task<bool> Eliminar(int id, int? idUsuario = null, string? ip = null, string? userAgent = null);
        Task<bool> Reactivar(int id, int? idUsuario = null);
        Task<REDABI_ComunidadCaracteristicasDTO> ObtenerCaracteristicas(int idComunidad);
        Task<string> ObtenerSiguienteClave(int entidad, int municipio, string localidad);
        Task<bool> MarcarExpedienteCompleto(int iCveComunidad, bool bCompleto);
        Task<REDABI_CM_ANEXO_V_ACTA_INTEGRACION_DTO?> ObtieneDatosAnexoV(int iCveComunidad);
        Task<REDABI_CM_ANEXO_V_COMITE_DTO?> ObtieneDatosComiteAnexoV(int iCveComunidad);
        Task<REDABI_CM_ANEXO_III_VALIDACION_TERRITORIAL_PARCELA_DTO?> ObtieneDatosAnexoIII(int iCveParcela);
        Task<REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO?> ObtieneDatosAnexoVII(int iCveComunidad);
        Task<bool> GuardarAnexoVII(REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO modelo);
        Task<List<REDABI_ParcelaProductorComunidadDTO>> ObtenerParcelasProductoresComunidad(int iCveComunidad);
        Task<REDABI_CM_ANEXO_II?> ObtieneDatosAnexoII(int iCveComunidad);
        Task<REDABI_CM_ANEXO_XVII?> ObtieneDatosAnexoXVII(int iCveProductor);
        Task<REDABI_CM_ANEXO_XVIII?> ObtieneDatosAnexoXVIII(int iCveProductor);
        Task<REDABI_CM_ANEXO_XVIII?> ObtieneDatosAnexoVII121Pages(int iCveComunidad);
        Task<bool> TransferirComunidad(REDABI_TransferirComunidadDTO dto);
        Task<REDABI_ElegibilidadTarjetaDTO> ValidarElegibilidadTarjeta(int iCveComunidad);
        Task<bool> GuardarDatosComiteTitular(REDABI_GuardarComiteTitularDTO modelo);
        Task<List<REDABI_SembrandoVidaProductorDTO>> ListaSembrandoVida(int iCveComunidad);
        Task<bool> DeclararSembrandoVida(int iCveComunidad, int iCveUsuario, List<int> iCveProductoresSembrandoVida);
        Task<bool> DeclararSiSembrandoVida(int iCveProductor, int iCveUsuario);
        Task<List<REDABI_SembrandoVida_CartaListaDTO>> ObtenerCartasSembrandoVidaLista(int iCveUsuario);
        Task<List<REDABI_SembrandoVida_CartaDatosDTO>> ObtenerCartasSembrandoVidaDatos(int iCveUsuario, List<int> iCveProductores);
    }
}
