using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_RolOperacion")]
public partial class MIG_RolOperacion
{
    [Key]
    public int iCveRolOperacion { get; set; }

    public int iCveRol { get; set; }

    public int iCvePagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    [ForeignKey("iCvePagina")]
    [InverseProperty("MIG_RolOperacions")]
    public virtual MIG_CatPagina iCvePaginaNavigation { get; set; } = null!;

    [ForeignKey("iCveRol")]
    [InverseProperty("MIG_RolOperacions")]
    public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;

    [ForeignKey("iCveUsuarioRegistro")]
    [InverseProperty("MIG_RolOperacioniCveUsuarioRegistroNavigations")]
    public virtual MIG_Usuario? iCveUsuarioRegistroNavigation { get; set; }

    [ForeignKey("iCveUsuarioUltimaActualizacion")]
    [InverseProperty("MIG_RolOperacioniCveUsuarioUltimaActualizacionNavigations")]
    public virtual MIG_Usuario? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
