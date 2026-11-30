using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatReporte")]
public partial class REDABI_CatReporte
{
    [Key]
    public int iCveReporte { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string cDescripcion { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string cSP { get; set; } = null!;

    [Required]
    public bool? bActivo { get; set; }
}
