using System;

namespace REDABI.DTO
{
    public class REDABI_Config2FADTO
    {
        public int iCveConfig2FA { get; set; }
        public int iCveUsuario { get; set; }
        public bool? bHabilitado { get; set; }
        public string? cSecretKey { get; set; }
        public bool? bVerificado { get; set; }
        public DateTime? dFechaActivacion { get; set; }
        public DateTime? dFechaUltimoUso { get; set; }
        public int? iIntentosVerificacion { get; set; }
    }
}
