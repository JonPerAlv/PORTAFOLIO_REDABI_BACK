using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatEstatusOperacion")]
public partial class REDABI_CatEstatusOperacion
{
    [Key]
    public int iCveEstatusOperacion { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string cTipoEstatusOperacion { get; set; } = null!;

    [StringLength(50)]
    public string? cDescEstatusOperacion { get; set; }

    public bool bActivo { get; set; }
}
