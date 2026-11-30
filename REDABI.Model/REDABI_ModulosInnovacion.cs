using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_ModulosInnovacion")]
public partial class REDABI_ModulosInnovacion
{
    [Key]
    public int iCveModulo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? cEntidadCalculada { get; set; }

    public int iCveComunidad { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cNombreModulo { get; set; } = null!;

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cLocalidad { get; set; } = null!;

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLatitud { get; set; }

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLongitud { get; set; }

    [Column(TypeName = "decimal(10, 4)")]
    public decimal dSuperficie { get; set; }

    public int iCveTipoSuelo { get; set; }

    public int iCveRegimenHidrico { get; set; }

    [Unicode(false)]
    public string cVariedadesTrabajadas { get; set; } = null!;

    public bool? bActivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    [ForeignKey("iCveEntidadFederativa, iCveMunicipio")]
    [InverseProperty("REDABI_ModulosInnovacions")]
    public virtual CatMunicipio? iCve { get; set; }

    [ForeignKey("iCveComunidad")]
    [InverseProperty("REDABI_ModulosInnovacions")]
    public virtual REDABI_ComunidadesMilpera? iCveComunidadNavigation { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_ModulosInnovacions")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCveRegimenHidrico")]
    [InverseProperty("REDABI_ModulosInnovacions")]
    public virtual REDABI_CatRegimenHidrico? iCveRegimenHidricoNavigation { get; set; }
}
