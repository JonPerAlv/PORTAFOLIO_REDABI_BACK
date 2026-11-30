using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_EstatusPage")]
public partial class MIG_EstatusPage
{
    [Key]
    public int iCveRegistro { get; set; }

    public int iCveCatEstatusPage { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaAplicacion { get; set; }

    public bool? bActivo { get; set; }

    [ForeignKey("iCveCatEstatusPage")]
    [InverseProperty("MIG_EstatusPages")]
    public virtual MIG_CatEstatusPage iCveCatEstatusPageNavigation { get; set; } = null!;
}
