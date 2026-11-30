using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.DTO
{
    public class REDABI_CM_ANEXO_III_VALIDACION_TERRITORIAL_PARCELA_DTO : REDABI_ParcelaDTO
    {
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cCURP { get; set; }
        public string? cTelefonoMovil { get; set; }
        public int? iFolioAnexo { get; set; }
        public string? cCvesCultivosAsociados { get; set; }
        public string? otrosCultivos { get; set; }
        public bool? bFrijol { get; set; }
        public bool? bCalabaza { get; set; }
        public bool? bChile { get; set; }
        public bool? bQuelites { get; set; }
        public bool? bOtros { get; set; }
    }
}
