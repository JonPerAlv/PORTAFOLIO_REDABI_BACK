using System;

namespace REDABI.DTO
{
    public class REDABI_ConfiguracionSistemaDTO
    {
        public string cClave { get; set; } = string.Empty;
        public string cValor { get; set; } = string.Empty;
        public string cTipoDato { get; set; } = "STRING";
        public string? cDescripcion { get; set; }
        public bool bModificablePorAdmin { get; set; } = true;
        public DateTime? dFechaModificacion { get; set; }
        public int? iCveUsuarioModificacion { get; set; }
    }
}
