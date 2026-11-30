using System;

namespace REDABI.Model.DTO
{
    public class REDABI_CatTipoDocumentoDTO
    {
        public int iCveTipoDocumento { get; set; }
        public string cDescTipoDocumento { get; set; } = null!;
        public string cAbreviatura { get; set; } = null!;
    }
}
