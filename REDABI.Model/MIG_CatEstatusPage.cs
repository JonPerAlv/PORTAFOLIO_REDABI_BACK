using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_CatEstatusPage")]
public partial class MIG_CatEstatusPage
{
    [Key]
    public int iCveCatEstatusPage { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescEstatusPage { get; set; }

    public bool? bActivo { get; set; }

    [InverseProperty("iCveCatEstatusPageNavigation")]
    public virtual ICollection<MIG_EstatusPage> MIG_EstatusPages { get; set; } = new List<MIG_EstatusPage>();
}
