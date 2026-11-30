using System;

namespace REDABI.Model.DTO
{
    public class REDABI_Comunidad_DocumentoDTO
    {
        public int iCveComunidadDocumento { get; set; }
        public int iCveComunidad { get; set; }
        public int iCveTipoDocumentoComunidad { get; set; }
        public string cDescTipoDocumento { get; set; }
        public string cGoogleDriveFileId { get; set; }
        public string cNombreOriginalArchivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public bool? bValidadoEstatal { get; set; }
        public int? iCveUsuarioValidacionEstatal { get; set; }
        public string? cUsuarioValidacionEstatal { get; set; }
        public DateTime? dFechaValidacionEstatal { get; set; }
        public string? cObservacionesValidacionEstatal { get; set; }
        public bool? bValidadoNC { get; set; }
        public int? iCveUsuarioValidacionNC { get; set; }
        public string? cUsuarioValidacionNC { get; set; }
        public DateTime? dFechaValidacionNC { get; set; }
        public string? cObservacionesValidacionNC { get; set; }
        public bool bEsCorreccion { get; set; }
        public bool bCorregido { get; set; }
        public bool bEnRevision { get; set; }
        public string? cObservacionesPrevias { get; set; }
        public DateTime? dFechaObservacionPrevia { get; set; }
        public string? cUsuarioObservacionPrevia { get; set; }
    }
}
