using System;

namespace REDABI.DTO
{
    public partial class REDABI_CatReporteDTO
    {
        public int iCveReporte { get; set; }
        public string cDescripcion { get; set; } = null!;
        public string cSP { get; set; } = null!;
        public bool? bActivo { get; set; }
    }
}
