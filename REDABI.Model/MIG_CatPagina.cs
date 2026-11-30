using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_CatPagina")]
public partial class MIG_CatPagina
{
    [Key]
    public int iCvePagina { get; set; }

    public int? iCveHerramienta { get; set; }

    [StringLength(200)]
    public string? cRuta { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCvePaginaNavigation")]
    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacions { get; set; } = new List<MIG_RolOperacion>();

    [ForeignKey("iCveHerramienta")]
    [InverseProperty("MIG_CatPaginas")]
    public virtual MIG_CatHerramientum? iCveHerramientaNavigation { get; set; }
}
