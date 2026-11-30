using System;

namespace REDABI.DTO
{
    public class REDABI_Parcelas_ComercializacionDTO
    {
        public int iCveParcelaComercializacion { get; set; }
        public int iCveParcela { get; set; }
        public string? cCanalVenta { get; set; }
        public string? cDestino { get; set; }
        public bool bActivo { get; set; }
    }
}
