using System;

namespace REDABI.DTO
{
    public class REDABI_AvisoDTO
    {
        public int iCveAviso { get; set; }
        public string cTitulo { get; set; } = null!;
        public string cContenido { get; set; } = null!;
        public string? cTipo { get; set; }
        public DateTime? dFechaInicio { get; set; }
        public DateTime? dFechaFin { get; set; }
        public DateTime? dFechaVigencia { get; set; }
        public bool bActivo { get; set; }
        public bool bRequiereConfirmacion { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public int? iCveUsuario { get; set; }
        public bool bConfirmadoPorMi { get; set; }
        public DateTime? dFechaConfirmacionPorMi { get; set; }
        public int iTotalConfirmaciones { get; set; }
    }

    public class REDABI_AvisoConfirmacionDTO
    {
        public int iCveAvisoConfirmacion { get; set; }
        public int iCveAviso { get; set; }
        public int iCveUsuario { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cUsuario { get; set; }
        public string? cDescRol { get; set; }
        public DateTime dFechaConfirmacion { get; set; }
        public short? iRespuesta { get; set; }
    }
}
