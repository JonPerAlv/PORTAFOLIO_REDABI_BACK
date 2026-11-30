using REDABI.DTO;
using Microsoft.AspNetCore.Http;
using REDABI.Model.DTO;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IDocumentosService
    {
        Task<List<REDABI_CatTipoDocumentoDTO>> ListarTiposDocumento();
        Task<List<REDABI_Productor_DocumentoDTO>> ListarDocumentosProductor(int iCveProductor);
        Task<object> SubirDocumentoProductor(IFormFile file, int iCveProductor, string curp, int iCveTipoDocumento, int iCveUsuario);
        Task<Stream> DescargarDocumento(string fileId);
        Task<bool> EliminarDocumentoProductor(int iCveProductorDocumento, string fileId);
        Task<(byte[] Bytes, string Curp)> DescargarZipProductor(int iCveProductor, int? entidadFiltro, bool esNC);

        Task<List<REDABI_CatTipoDocumentoComunidadDTO>> ListarTiposDocumentoComunidad();
        Task<List<REDABI_Comunidad_DocumentoDTO>> ListarDocumentosComunidad(int iCveComunidad);
        Task<object> SubirDocumentoComunidad(IFormFile file, int iCveComunidad, string claveComunidad, int iCveTipoDocumentoComunidad, int iCveUsuario);
        Task<bool> EliminarDocumentoComunidad(int iCveComunidadDocumento, string fileId);
        Task<(byte[] Bytes, string Clave)> DescargarZipComunidad(int iCveComunidad, int? entidadFiltro, int? tecnicoFiltro, bool esNC);

        Task<REDABI_DashboardRastreoDTO> ObtenerRastreoDocumental(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null);
        Task<byte[]> DescargarZipRastreo(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null);
        Task<List<REDABI_CatZonaDTO>> ListarZonasEstado(int? idEntidad);

        Task<bool> ValidarDocumentoProductor(ValidarDocumentoDTO model, int idUsuario);
        Task<bool> ValidarDocumentoComunidad(ValidarDocumentoDTO model, int idUsuario);

        Task<List<ConfiguracionDriveDTO>> ListarConfiguracionesDrive();
        Task<bool> ActivarNuevaConfiguracionDrive(NuevaConfiguracionDriveDTO model);
        Task<int> UpsertConfiguracionDrive(ConfiguracionDriveDTO model);
        Task<bool> MarcarComunidadCompleto(int iCveComunidad, bool bCompleto);

        // Carta Sembrando Vida
        Task<REDABI_SembrandoVida_CartaFirmadaRespuestaDTO> ObtenerCartaSembrandoVida(int iCveProductor);
        Task<bool> SubirCartaSembrandoVida(IFormFile file, int iCveProductor, int iCveUsuario);
        Task<bool> EliminarCartaSembrandoVida(int iCveCartaFirmada, int iCveUsuario);

        Task<List<REDABI_SembrandoVida_DocumentoSuspensionDTO>> ListarSuspensionSembrandoVida(int iCveComunidad);
        Task<bool> SubirSuspensionSembrandoVida(IFormFile file, int iCveProductor, int iTipoDocumento, int iCveUsuario);
        Task<bool> EliminarSuspensionSembrandoVida(int iCveDocumentoSuspension, int iCveUsuario);
        Task<REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO> ObtenerSuspensionSembrandoVida(int iCveDocumentoSuspension);
        Task<(Stream Contenido, string ContentType, string NombreDescarga)> DescargarSuspensionSembrandoVida(REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO documento);
    }
}
