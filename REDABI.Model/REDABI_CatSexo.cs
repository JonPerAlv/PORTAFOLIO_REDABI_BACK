using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatSexo")]
public partial class REDABI_CatSexo
{
    [Key]
    public int iCveSexo { get; set; }

    [StringLength(50)]
    public string? cDescSexo { get; set; }

    public bool? bActivo { get; set; }
}
