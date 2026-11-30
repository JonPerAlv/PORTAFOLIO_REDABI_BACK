using System;

namespace REDABI.Model.DTO
{
    public class REDABI_CatTipoDocumentoComunidadDTO
    {
        public int iCveTipoDocumentoComunidad { get; set; }
        public string cDescTipoDocumento { get; set; } = null!;
        public string cAbreviatura { get; set; } = null!;
        public string? cMotivoApoyo { get; set; }
        public bool bRequerido { get; set; } = true;
    }
}
