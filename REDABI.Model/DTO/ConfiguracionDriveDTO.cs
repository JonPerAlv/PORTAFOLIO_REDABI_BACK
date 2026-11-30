using System;

namespace REDABI.Model.DTO
{
    public class ConfiguracionDriveDTO
    {
        public int iCveConfiguracionDrive { get; set; }
        public string cNombreUnidad { get; set; } = null!;
        public string? cDriveId { get; set; }
        public string cFolderIdProductor { get; set; } = null!;
        public string cFolderIdComunidad { get; set; } = null!;
        public bool bActivo { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime? dFechaLlenado { get; set; }
        public string? cObservaciones { get; set; }
    }

    public class NuevaConfiguracionDriveDTO
    {
        public string cNombreUnidad { get; set; } = null!;
        public string? cDriveId { get; set; }
        public string cFolderIdProductor { get; set; } = null!;
        public string cFolderIdComunidad { get; set; } = null!;
        public string? cObservaciones { get; set; }
    }
}
