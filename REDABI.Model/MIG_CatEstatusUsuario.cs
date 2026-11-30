using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class MIG_CatEstatusUsuario
{
    [Key]
    public int iCveEstatus { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescEstatus { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCveEstatusNavigation")]
    public virtual ICollection<MIG_Usuario> MIG_Usuarios { get; set; } = new List<MIG_Usuario>();
}
