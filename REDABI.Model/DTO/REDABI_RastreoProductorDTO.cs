using System;

namespace REDABI.Model.DTO
{
    public class REDABI_RastreoProductorDTO
    {
        public int iCveProductor { get; set; }
        public int iCveComunidad { get; set; }
        public string cNombreComunidad { get; set; } = null!;
        public string cNombreProductor { get; set; } = null!;
        public string cCURP { get; set; } = null!;
        public string? cClaveComunidad { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cEntidad { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cMunicipio { get; set; }
        public int? iCveEstatusOperacionTecnico { get; set; }
        public string? cEstatusOperacionTecnico { get; set; }
        public int iTotalRequeridos { get; set; }
        public int iTotalCargados { get; set; }
        public int iTotalValidados { get; set; }
        public int iTotalRechazados { get; set; }
        public int iTotalPendientes { get; set; }
        public bool bExpedienteCompletoTecnico { get; set; }
        public int iValidadosEstatal { get; set; }
        public int iNoValidadosEstatal { get; set; }
        public int iValidadosNC { get; set; }
        public int iNoValidadosNC { get; set; }
        public string? cDocumentosFaltantes { get; set; }
    }
}
