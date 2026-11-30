using System;

namespace REDABI.Model.DTO
{
    public class CatEtapaFenologicaDTO
    {
        public int iCveEtapaFenologica { get; set; }
        public string cNombreEtapa { get; set; } = string.Empty;
        public string? cDescripcion { get; set; }
        public int iOrden { get; set; }
    }

    public class SeguimientoVegetativoDTO
    {
        public int iCveSeguimiento { get; set; }
        public int iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public int? iCveProductor { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cCURP { get; set; }
        public int iCveEtapaFenologica { get; set; }
        public string? cNombreEtapa { get; set; }
        public string? cDescripcionEtapa { get; set; }
        public int iOrdenEtapa { get; set; }
        public string cObservacionesAgronomicas { get; set; } = string.Empty;
        public string? cFotografiaUrl { get; set; }
        public string? cGoogleDriveFileId { get; set; }
        public string? cCoordenadasGPS { get; set; }
        public DateTime dFechaVisita { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int iCveUsuarioRegistro { get; set; }
    }

    public class InsertarSeguimientoVegetativoDTO
    {
        public int iCveComunidad { get; set; }
        public int? iCveProductor { get; set; }
        public int iCveEtapaFenologica { get; set; }
        public string cObservacionesAgronomicas { get; set; } = string.Empty;
        public string? cCoordenadasGPS { get; set; }
        public DateTime dFechaVisita { get; set; }
        public int iCveUsuarioRegistro { get; set; }
    }
}
