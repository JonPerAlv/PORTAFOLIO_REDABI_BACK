using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_UsuariosDetalle")]
public partial class MIG_UsuariosDetalle
{
    [Key]
    public int iCveRegistro { get; set; }

    public int? iCveUsuario { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cPrimerApellido { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cSegundoApellido { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombre { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? cCURP { get; set; }

    [StringLength(20)]
    public string? cTelefono { get; set; }

    [StringLength(50)]
    public string? cEmail { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimaActualizacion { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("MIG_UsuariosDetalles")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCveUsuario")]
    [InverseProperty("MIG_UsuariosDetalleiCveUsuarioNavigations")]
    public virtual MIG_Usuario? iCveUsuarioNavigation { get; set; }

    [ForeignKey("iCveUsuarioRegistro")]
    [InverseProperty("MIG_UsuariosDetalleiCveUsuarioRegistroNavigations")]
    public virtual MIG_Usuario? iCveUsuarioRegistroNavigation { get; set; }

    [ForeignKey("iCveUsuarioUltimaActualizacion")]
    [InverseProperty("MIG_UsuariosDetalleiCveUsuarioUltimaActualizacionNavigations")]
    public virtual MIG_Usuario? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
