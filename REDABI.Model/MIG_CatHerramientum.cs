using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class MIG_CatHerramientum
{
    [Key]
    public int iCveHerramienta { get; set; }

    [StringLength(200)]
    public string? cDescHerramienta { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCveHerramientaNavigation")]
    public virtual ICollection<MIG_CatPagina> MIG_CatPaginas { get; set; } = new List<MIG_CatPagina>();
}
