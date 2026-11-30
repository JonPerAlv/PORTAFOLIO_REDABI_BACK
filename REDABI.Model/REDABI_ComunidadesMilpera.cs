using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Index("iCveTecnico", "iCveEntidadFederativa", "iCveMunicipio", "cNombreComunidad", Name = "UQ_ComunidadesMilperas_Tecnico_Nombre", IsUnique = true)]
public partial class REDABI_ComunidadesMilpera
{
    [Key]
    public int iCveComunidad { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? cEntidadCalculada { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? cClaveComunidad { get; set; }

    public int iCveTecnico { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cNombreComunidad { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime dFechaConstitucion { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cLocalidad { get; set; } = null!;

    public int iCveEstatusOperacion { get; set; }

    [Column(TypeName = "decimal(10, 4)")]
    public decimal dSuperficieAproximada { get; set; }

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLatitud { get; set; }

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLongitud { get; set; }

    [Required]
    public bool? bActivo { get; set; }

    public bool bExpedienteCompletoTecnico { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public int? iCveProductor_Presi_T { get; set; }

    public int? iCveProductor_Presi_S { get; set; }

    public int? iCveProductor_Secr_T { get; set; }

    public int? iCveProductor_Secr_S { get; set; }

    public int? iCveProductor_Teso_T { get; set; }

    public int? iCveProductor_Teso_S { get; set; }

    public int? iCveProductor_Voc1_T { get; set; }

    public int? iCveProductor_Voc1_S { get; set; }

    public int? iCveProductor_Voc2_T { get; set; }

    public int? iCveProductor_Voc2_S { get; set; }

    public int? iCveProductor_Guardian { get; set; }

    public int? iCveEstatusGuardian { get; set; }
    public string? cNombresLocales { get; set; }
    public int? iNumeroClasesLocales { get; set; }
    public int? iCveCultivoPredominante { get; set; }
    public int? iTotalProductoresParticipantes { get; set; }

    [InverseProperty("iCveComunidadNavigation")]
    public virtual ICollection<REDABI_ModulosInnovacion> REDABI_ModulosInnovacions { get; set; } = new List<REDABI_ModulosInnovacion>();

    [InverseProperty("iCveComunidadNavigation")]
    public virtual ICollection<REDABI_Productore> REDABI_Productores { get; set; } = new List<REDABI_Productore>();

    [ForeignKey("iCveEntidadFederativa, iCveMunicipio")]
    [InverseProperty("REDABI_ComunidadesMilperas")]
    public virtual CatMunicipio iCve { get; set; } = null!;

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_ComunidadesMilperas")]
    public virtual CatEntidadFederativa iCveEntidadFederativaNavigation { get; set; } = null!;

    [ForeignKey("iCveTecnico")]
    [InverseProperty("REDABI_ComunidadesMilperas")]
    public virtual REDABI_Tecnico iCveTecnicoNavigation { get; set; } = null!;

    [InverseProperty("iCveComunidadNavigation")]
    public virtual ICollection<REDABI_Parcela> REDABI_Parcelas { get; set; } = new List<REDABI_Parcela>();
}
