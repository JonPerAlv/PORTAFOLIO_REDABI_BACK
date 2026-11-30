using System;

namespace REDABI.DTO;

public class MIG_UsuariosListaDTO
{
    public int? iCveUsuario { get; set; }
    public int? iCveTecnico { get; set; }
    public int? iCveEntidadFederativa { get; set; }
    public string? cUsuario { get; set; }
    public string? cNombrePersona { get; set; }
    public string? cEmail { get; set; }
    public int? iCveRol { get; set; }
    public string? NombreRol { get; set; }
    public int? iCveEstatus { get; set; }
    public string? NombreEstatus { get; set; }
    public string? cDescEntidadFederativa { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }
    public bool? bHabilitado2FA { get; set; }
    public string? cCURP { get; set; }
}
