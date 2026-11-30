using REDABI.DTO;
using REDABI.Model.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public interface IDocumentosRepository
    {
        Task<List<REDABI_Productor_DocumentoDTO>> ListarDocumentosProductor(int iCveProductor);
        Task<List<REDABI_CatTipoDocumentoDTO>> ListarTiposDocumento();
        Task<int> InsertarDocumentoProductor(int iCveProductor, int iCveTipoDocumento, string cGoogleDriveFileId, string cNombreOriginalArchivo, int iCveUsuarioRegistro);
        Task EliminarDocumentoProductor(int iCveProductorDocumento);

        // Carta Sembrando Vida
        Task<REDABI_SembrandoVida_CartaFirmadaRespuestaDTO> ObtenerCartaSembrandoVida(int iCveProductor);
        Task<int> GuardarCartaSembrandoVida(int iCveProductor, string cFileId, string cNombreArchivo, int iCveUsuario);
        Task<bool> EliminarCartaSembrandoVida(int iCveCartaFirmada, int iCveUsuario);

        // Formatos de suspensión Sembrando Vida
        Task<List<REDABI_SembrandoVida_DocumentoSuspensionDTO>> ListarSuspensionSembrandoVida(int iCveComunidad);
        Task<REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO?> ObtenerSuspensionSembrandoVida(int iCveDocumentoSuspension);
        Task<int> GuardarSuspensionSembrandoVida(int iCveProductor, int iTipoDocumento, string cFileId, string cNombreArchivo, int iCveUsuario);
        Task<bool> EliminarSuspensionSembrandoVida(int iCveDocumentoSuspension, int iCveUsuario);

        // Comunidad Milpera Documents
        Task<List<REDABI_Comunidad_DocumentoDTO>> ListarDocumentosComunidad(int iCveComunidad);
        Task<List<REDABI_CatTipoDocumentoComunidadDTO>> ListarTiposDocumentoComunidad();
        Task<int> InsertarDocumentoComunidad(int iCveComunidad, int iCveTipoDocumentoComunidad, string cGoogleDriveFileId, string cNombreOriginalArchivo, int iCveUsuarioRegistro);
        Task EliminarDocumentoComunidad(int iCveComunidadDocumento);

        // Tracking Module
        Task<REDABI_DashboardRastreoDTO> ObtenerRastreoDocumental(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null);
        Task<List<REDABI_CatZonaDTO>> ListarZonasEstado(int idEntidad);
        Task<bool> MarcarComunidadCompleto(int iCveComunidad, bool bCompleto);
        Task<bool> EsEdicionPermitida(int? iCveComunidad, string cObjeto, int iCveObjeto, int? iCveTipoDocumento = null);
        Task<bool> EsEdicionPermitidaDocComunidad(int iCveComunidadDocumento);
        Task<bool> EsEdicionPermitidaDocProductor(int iCveProductorDocumento);

        // Validation methods
        Task<bool> ValidarDocumentoProductor(int iCveProductorDocumento, bool? bValidado, int iCveUsuarioValidacion, string cObservacionesValidacion, string cTipoValidacion);
        Task<bool> ValidarDocumentoComunidad(int iCveComunidadDocumento, bool? bValidado, int iCveUsuarioValidacion, string cObservacionesValidacion, string cTipoValidacion);

        // Drive Configuration
        Task<(string folderIdProductor, string folderIdComunidad)> ObtenerCarpetasDriveActivas();
        Task<List<ConfiguracionDriveDTO>> ListarConfiguracionesDrive();
        Task<bool> ActivarNuevaConfiguracionDrive(NuevaConfiguracionDriveDTO dto);
        Task<int> UpsertConfiguracionDrive(ConfiguracionDriveDTO dto);
    }
}
