using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatPuesto")]
public partial class REDABI_CatPuesto
{
    [Key]
    public int iCvePuesto { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string cDescPuesto { get; set; } = null!;

    public bool? bActivo { get; set; }
}
