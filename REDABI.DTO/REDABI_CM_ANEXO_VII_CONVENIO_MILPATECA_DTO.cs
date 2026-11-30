using System;

namespace REDABI.DTO
{
    public class REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO
    {
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public DateTime? dFechaConstitucion { get; set; }
        public string? cLocalidad { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        public string? cDescMunicipio { get; set; }

        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }

        public string? cRepresentanteEstatal { get; set; }
        public string? cOficioAcreditacion { get; set; }

        public string? cNombrePresidente { get; set; }
        public string? cCurpPresidente { get; set; }
        public string? cNombreSecretario { get; set; }
        public string? cCurpSecretario { get; set; }
        public string? cNombreTesorero { get; set; }
        public string? cCurpTesorero { get; set; }
        public string? cNombreVocal1 { get; set; }
        public string? cNombreVocal2 { get; set; }

        public string? cFolioConvenio { get; set; }
        public DateTime? dFechaConvenio { get; set; }
        public string? cDomicilioNotificaciones { get; set; }
        public decimal dMontoSubsidio { get; set; }
        public string? cMontoSubsidioLetra { get; set; }
        public string? cBanco { get; set; }
        public string? cClabeInterbancaria { get; set; }
    }
}
