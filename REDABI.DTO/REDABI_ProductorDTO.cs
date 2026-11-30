using REDABI.Model;
using System;

namespace REDABI.DTO
{
    public class REDABI_ProductorDTO : REDABI_Productor
    {
        public string? cMunicipio { get; set; }
        public string? cLocalidadDesc { get; set; }
        public int iCveTecnico { get; set; }
        public string? cDescGrupoIndigena { get; set; }
        public int totalDocumentos { get; set; }
        public int iTotalRequeridos { get; set; }
        public int iTotalCargados { get; set; }
        public int iTotalParcelas { get; set; }
        public int iTotalValidados { get; set; }
        public int iTotalRechazados { get; set; }
        public int iTotalPendientes { get; set; }
        public bool bTieneObservacion { get; set; }
        public bool bObservado { get; set; }
        public bool bCorregido { get; set; }
        public bool bEnRevision { get; set; }
        public string? cMotivoBaja { get; set; }
        public DateTime? dFechaBaja { get; set; }
        public string? cUsuarioBaja { get; set; }
    }
}
