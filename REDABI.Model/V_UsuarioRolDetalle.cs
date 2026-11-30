using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Keyless]
public partial class V_UsuarioRolDetalle
{
    public int iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    [StringLength(200)]
    public string? cUsuario { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombrePersona { get; set; }

    [StringLength(200)]
    public string? cPassword { get; set; }

    [StringLength(200)]
    public string? cEmail { get; set; }

    public int iCveRol { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescRol { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    [StringLength(200)]
    public string? cDescEntidadFederativa { get; set; }

    public int iCveEstatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaUltimaActualizacion { get; set; }
}
