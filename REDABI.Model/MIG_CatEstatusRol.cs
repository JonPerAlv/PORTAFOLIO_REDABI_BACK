using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_CatEstatusRol")]
public partial class MIG_CatEstatusRol
{
    [Key]
    public int iCveEstatus { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescEstatus { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCveEstatusNavigation")]
    public virtual ICollection<MIG_CatRol> MIG_CatRols { get; set; } = new List<MIG_CatRol>();
}
