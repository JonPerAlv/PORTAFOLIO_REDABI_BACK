using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatUniversidad")]
public partial class REDABI_CatUniversidad
{
    [Key]
    public int iCveUniversidad { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string cDescUniversidad { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? cRazonSocial { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public bool? bActivo { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_CatUniversidads")]
    public virtual CatEntidadFederativa iCveEntidadFederativaNavigation { get; set; } = null!;
}
