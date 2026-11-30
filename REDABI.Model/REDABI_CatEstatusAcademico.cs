using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatEstatusAcademico")]
public partial class REDABI_CatEstatusAcademico
{
    [Key]
    public int iCveEstatusAcademico { get; set; }

    [StringLength(50)]
    public string? cDescEstatusAcademico { get; set; }

    public bool? bActivo { get; set; }

    public int? iOrden { get; set; }

    [Required]
    public bool? bEstatus { get; set; }
}
