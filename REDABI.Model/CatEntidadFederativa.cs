using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("CatEntidadFederativa")]
[Index("iCveEntidadFederativa", Name = "IX_CatEntidadFederativa_ID")]
public partial class CatEntidadFederativa
{
    [Key]
    public int iCveEntidadFederativa { get; set; }

    public int? iOrden { get; set; }

    [StringLength(200)]
    public string? cDescEntidadFederativa { get; set; }

    public bool bEstatus { get; set; }

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<CatMunicipio> CatMunicipios { get; set; } = new List<CatMunicipio>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<MIG_Usuario> MIG_Usuarios { get; set; } = new List<MIG_Usuario>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalles { get; set; } = new List<MIG_UsuariosDetalle>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_CatUniversidad> REDABI_CatUniversidads { get; set; } = new List<REDABI_CatUniversidad>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_ComunidadesMilpera> REDABI_ComunidadesMilperas { get; set; } = new List<REDABI_ComunidadesMilpera>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_ModulosInnovacion> REDABI_ModulosInnovacions { get; set; } = new List<REDABI_ModulosInnovacion>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_Parcela> REDABI_Parcelas { get; set; } = new List<REDABI_Parcela>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_Productore> REDABI_Productores { get; set; } = new List<REDABI_Productore>();

    [InverseProperty("iCveEntidadFederativaNavigation")]
    public virtual ICollection<REDABI_Tecnico> REDABI_Tecnicos { get; set; } = new List<REDABI_Tecnico>();
}
