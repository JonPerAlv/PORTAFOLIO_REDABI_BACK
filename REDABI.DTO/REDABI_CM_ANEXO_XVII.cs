using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.DTO
{
    public class REDABI_CM_ANEXO_XVII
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
        public string? cNombreProductor { get; set; }
        public string? cCurpProd { get; set; }
        public string? cDescLocalidad { get; set; }
        public DateTime? dFechaCarta { get; set; }
        public DateTime? dFechaSolicitud { get; set; }
        public string? cNumIdentificacion { get; set; }
        public string? cDomicilio { get; set; }
        public string? cNumero { get; set; }
        public int? iCP { get; set; }
    }
}
