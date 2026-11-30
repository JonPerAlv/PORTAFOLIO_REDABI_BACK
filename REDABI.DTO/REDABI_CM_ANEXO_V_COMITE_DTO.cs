using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.DTO
{
    public class REDABI_CM_ANEXO_V_COMITE_DTO
    {
        public string PRES_TITU { get; set; } = string.Empty;
        public string PRES_SUP { get; set; } = string.Empty;
        public string SECR_TITU { get; set; } = string.Empty;
        public string SECR_SUP { get; set; } = string.Empty;
        public string TES_TITU { get; set; } = string.Empty;
        public string TES_SUP { get; set; } = string.Empty;
        public string VOC1_TITU { get; set; } = string.Empty;
        public string VOC1_SUP { get; set; } = string.Empty;
        public string VOC2_TITU { get; set; } = string.Empty;
        public string VOC2_SUP { get; set; } = string.Empty;
        public string TECNICO { get; set; } = string.Empty;
        public string GUARDIAN { get; set; } = string.Empty;
        public int iCveEstatusGuardian { get; set; } = 0;
        public int iCveTecnico { get; set; }
    }
}
