using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.DTO
{
    public class REDABI_CM_ANEXO_V_ACTA_INTEGRACION_DTO : REDABI_ComunidadesMilperaDTO
    {        
        public int TotalProductores { get; set; }        
        public int TotalHombres { get; set; }
        public int TotalMujeres { get; set; }
    }
}
