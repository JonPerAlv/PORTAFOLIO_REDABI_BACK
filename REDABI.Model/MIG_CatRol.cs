using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_CatRol")]
public partial class MIG_CatRol
{
    [Key]
    public int iCveRol { get; set; }

    public int? iCveEstatus { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescRol { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaultimaActualizacion { get; set; }

    [InverseProperty("iCveRolNavigation")]
    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacions { get; set; } = new List<MIG_RolOperacion>();

    [InverseProperty("iCveRolNavigation")]
    public virtual ICollection<MIG_Usuario> MIG_Usuarios { get; set; } = new List<MIG_Usuario>();

    [ForeignKey("iCveEstatus")]
    [InverseProperty("MIG_CatRols")]
    public virtual MIG_CatEstatusRol? iCveEstatusNavigation { get; set; }
}
