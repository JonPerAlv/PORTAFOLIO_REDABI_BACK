using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatCategoriaCultivo")]
public partial class REDABI_CatCategoriaCultivo
{
    [Key]
    public int iCveCategoriaCultivo { get; set; }

    [StringLength(50)]
    public string? cDescCategoriaCultivo { get; set; }

    public bool bActivo { get; set; }
}
