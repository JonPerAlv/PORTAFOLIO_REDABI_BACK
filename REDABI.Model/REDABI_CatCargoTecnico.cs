using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatCargoTecnico")]
public partial class REDABI_CatCargoTecnico
{
    [Key]
    public int iCveCargoTecnico { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? cDescCargoTecnico { get; set; }

    public bool bActivo { get; set; }
}
