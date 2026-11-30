using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[PrimaryKey("iCveEntidadFederativa", "iCveMunicipio")]
[Table("CatMunicipio")]
[Index("iCveEntidadFederativa", "iCveMunicipio", Name = "IX_CatMunicipio_Entidad")]
[Index("iCveMunicipio", Name = "IX_CatMunicipio_ID")]
[Index("iCveMunicipio", "iCveEntidadFederativa", Name = "UK_CatMunicipio_Entidad", IsUnique = true)]
public partial class CatMunicipio
{
    [Key]
    public int iCveEntidadFederativa { get; set; }

    [Key]
    public int iCveMunicipio { get; set; }

    [StringLength(200)]
    public string? cDescMunicipio { get; set; }

    public bool bEstatus { get; set; }

    [InverseProperty("iCve")]
    public virtual ICollection<REDABI_ComunidadesMilpera> REDABI_ComunidadesMilperas { get; set; } = new List<REDABI_ComunidadesMilpera>();

    [InverseProperty("iCve")]
    public virtual ICollection<REDABI_ModulosInnovacion> REDABI_ModulosInnovacions { get; set; } = new List<REDABI_ModulosInnovacion>();

    [InverseProperty("iCve")]
    public virtual ICollection<REDABI_Parcela> REDABI_Parcelas { get; set; } = new List<REDABI_Parcela>();

    [InverseProperty("iCve")]
    public virtual ICollection<REDABI_Productore> REDABI_Productores { get; set; } = new List<REDABI_Productore>();

    [InverseProperty("iCve")]
    public virtual ICollection<REDABI_Tecnico> REDABI_Tecnicos { get; set; } = new List<REDABI_Tecnico>();

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("CatMunicipios")]
    public virtual CatEntidadFederativa iCveEntidadFederativaNavigation { get; set; } = null!;
}
