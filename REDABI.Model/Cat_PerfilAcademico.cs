using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("Cat_PerfilAcademico")]
[Index("iCvePerfilAcademico", Name = "IX_Cat_PerfilAcademico_ID")]
public partial class Cat_PerfilAcademico
{
    [Key]
    public int iCvePerfilAcademico { get; set; }

    [StringLength(200)]
    public string? cDescPerfilAcademico { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCvePerfilAcademicoNavigation")]
    public virtual ICollection<REDABI_Tecnico> REDABI_Tecnicos { get; set; } = new List<REDABI_Tecnico>();
}
