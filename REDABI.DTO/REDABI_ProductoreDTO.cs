using System;

namespace REDABI.DTO
{
    public partial class REDABI_ProductoreDTO
    {
        public int iCveProductor { get; set; }
        public int iCveComunidad { get; set; }
        public string cCURP { get; set; } = null!;
        public string cNombre { get; set; } = null!;
        public string cPrimerApellido { get; set; } = null!;
        public string? cSegundoApellido { get; set; }
        public int? iCveSexo { get; set; }
        public DateTime dFechaIngreso { get; set; }
        public bool bDatosVerificados { get; set; }
        public bool? bPuebloIndigena { get; set; }
        public int? iCvePuebloIndigena { get; set; }
        public bool? bHablaLengua { get; set; }
        public int? iCveLenguaIndigena { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        public string cLocalidad { get; set; } = null!;
        public string? cClaveGeo { get; set; }
        public string? cTelefonoMovil { get; set; }
        public string? cEmail { get; set; }
        public bool? bActivo { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int? iFolioAnexo { get; set; }
        public int iTotalRequeridos { get; set; }
        public int iTotalCargados { get; set; }
        public int iTotalParcelas { get; set; }
        public int totalDocumentos => iTotalCargados;
    }
}
