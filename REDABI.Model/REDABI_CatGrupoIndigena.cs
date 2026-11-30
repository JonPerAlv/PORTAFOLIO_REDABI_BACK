using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatGrupoIndigena")]
public partial class REDABI_CatGrupoIndigena
{
    [Key]
    public int iCveGrupoIndigena { get; set; }

    [StringLength(50)]
    public string? cDescGrupoIndigena { get; set; }

    [Required]
    public bool? bActivo { get; set; }

    [InverseProperty("iCvePuebloIndigenaNavigation")]
    public virtual ICollection<REDABI_Productore> REDABI_Productores { get; set; } = new List<REDABI_Productore>();
}
