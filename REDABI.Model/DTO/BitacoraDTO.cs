using System;

namespace REDABI.Model.DTO
{
    public class CatTipoActividadBitacoraDTO
    {
        public int iCveTipoActividad { get; set; }
        public string cDescTipoActividad { get; set; } = string.Empty;
    }

    public class BitacoraActividadDTO
    {
        public int iCveBitacora { get; set; }
        public int iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public int iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        public string? cDescMunicipio { get; set; }
        public int iCveTipoActividad { get; set; }
        public string? cDescTipoActividad { get; set; }
        public string cDescripcionActividad { get; set; } = string.Empty;
        public int iConteoHombres { get; set; }
        public int iConteoMujeres { get; set; }
        public int iConteoTotal { get; set; }
        public string? cEvidenciaFotograficaUrl { get; set; }
        public string? cGoogleDriveFileId { get; set; }
        public string? cCoordenadasGPS { get; set; }
        public DateTime dFechaActividad { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int iCveUsuarioRegistro { get; set; }

        public string cEstatusValidacion { get; set; } = "PENDIENTE";
        public string? cObservacionesEstatal { get; set; }
        public DateTime? dFechaValidacion { get; set; }
        public int? iCveUsuarioValidacion { get; set; }
    }

    public class InsertarBitacoraDTO
    {
        public int iCveTecnico { get; set; }
        public int iCveComunidad { get; set; }
        public int iCveTipoActividad { get; set; }
        public string cDescripcionActividad { get; set; } = string.Empty;
        public int iConteoHombres { get; set; }
        public int iConteoMujeres { get; set; }
        public string? cCoordenadasGPS { get; set; }
        public DateTime dFechaActividad { get; set; }
        public int iCveUsuarioRegistro { get; set; }
    }

    public class ValidarBitacoraDTO
    {
        public int iCveBitacora { get; set; }
        public string cEstatusValidacion { get; set; } = "APROBADO";
        public string? cObservacionesEstatal { get; set; }
        public int iCveUsuarioValidacion { get; set; }
    }
}
