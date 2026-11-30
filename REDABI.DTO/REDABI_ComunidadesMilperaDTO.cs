using System;

namespace REDABI.DTO
{
    public class REDABI_ComunidadesMilperaDTO
    {
        public int iCveComunidad { get; set; }
        public int iCveTecnico { get; set; }
        public string cNombreComunidad { get; set; } = null!;
        public DateTime dFechaConstitucion { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        public string cLocalidad { get; set; } = null!;
        public int iCveEstatusOperacion { get; set; }
        public decimal dSuperficieAproximada { get; set; }
        public decimal dLatitud { get; set; }
        public decimal dLongitud { get; set; }
        public bool bActivo { get; set; }
        public string? cClaveComunidad { get; set; }

        public string? cEntidad { get; set; }
        public string? cMunicipio { get; set; }
        public string? cDescLocalidad { get; set; }

        public int iNumeroProductores { get; set; }
        public int iProductoresBaja { get; set; }
        public int iCveUsuarioRegistro { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int? iCveProductor_Presi_T { get; set; }
        public int? iCveProductor_Presi_S { get; set; }
        public int? iCveProductor_Secr_T { get; set; }
        public int? iCveProductor_Secr_S { get; set; }
        public int? iCveProductor_Teso_T { get; set; }
        public int? iCveProductor_Teso_S { get; set; }
        public int? iCveProductor_Voc1_T { get; set; }
        public int? iCveProductor_Voc1_S { get; set; }
        public int? iCveProductor_Voc2_T { get; set; }
        public int? iCveProductor_Voc2_S { get; set; }
        public int? iCveProductor_Guardian { get; set; }
        public int? iCveEstatusGuardian { get; set; }
        public bool bExpedienteCompletoTecnico { get; set; }
        public bool? bComunidadCompleta { get; set; }
        public string? cNombresLocales { get; set; }
        public int? iNumeroClasesLocales { get; set; }
        public int? iCveCultivoPredominante { get; set; }
        public int? iTotalProductoresParticipantes { get; set; }
        public int iTotalRequeridos { get; set; }
        public int iTotalCargados { get; set; }
        public int iValidadosEstatal { get; set; }
        public int iNoValidadosEstatal { get; set; }
        public int iValidadosNC { get; set; }
        public int iNoValidadosNC { get; set; }
        public int iTotalValidados { get; set; }
        public int iTotalRechazados { get; set; }
        public int iTotalPendientes { get; set; }
        public string? cEstadoRevision { get; set; }
        public string? cEtapaExpedienteRevision { get; set; }
        public int? iCveExpedienteRevision { get; set; }
        public DateTime? dFechaDeclaracionSV { get; set; }
        public int? iCveUsuarioDeclaracionSV { get; set; }
        public int iProductoresPSV { get; set; }
        public int iProductoresPSVPendientes { get; set; }
    }
}
