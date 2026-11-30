using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatCultivoSistema")]
public partial class REDABI_CatCultivoSistema
{
    [Key]
    public int iCveCultivoSistema { get; set; }

    public int iCveCategoriaCultivo { get; set; }

    [StringLength(50)]
    public string? cDescCultivoSistema { get; set; }

    [StringLength(50)]
    public string? cClave { get; set; }

    public bool bActivo { get; set; }
}
