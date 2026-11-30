using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatCicloProductivo")]
public partial class REDABI_CatCicloProductivo
{
    [Key]
    public int iCveCicloProductivo { get; set; }

    [StringLength(50)]
    public string? cDescCicloProductivo { get; set; }

    [Required]
    public bool? bActivo { get; set; }
}
