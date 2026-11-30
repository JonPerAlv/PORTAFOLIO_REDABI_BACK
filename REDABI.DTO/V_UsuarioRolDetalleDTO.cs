using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class V_UsuarioRolDetalleDTO
{
    public int? iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    public string? cUsuario { get; set; }

    public string? cNombrePersona { get; set; }

    public string? cPassword { get; set; }

    public string? cEmail { get; set; }

    public int? iCveRol { get; set; }

    public string? cDescRol { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}

