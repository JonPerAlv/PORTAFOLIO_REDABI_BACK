using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatGradoAcademico")]
public partial class REDABI_CatGradoAcademico
{
    [Key]
    public int iCveGradoAcademico { get; set; }

    [StringLength(100)]
    public string? cDescGradoAcademico { get; set; }

    public bool? bActivo { get; set; }

    public int? iOrden { get; set; }

    [Required]
    public bool? bEstatus { get; set; }
}
