using System;

namespace REDABI.DTO
{
    public class REDABI_TokensVerificacionDTO
    {
        public int iCveTokenVerificacion { get; set; }
        public int iCveUsuario { get; set; }
        public string? cToken { get; set; }
        public int? iTipoToken { get; set; }
        public DateTime? dFechaExpiracion { get; set; }
        public bool? bUsado { get; set; }
        public DateTime? dFechaUso { get; set; }
        public string? cIP { get; set; }
    }
}
