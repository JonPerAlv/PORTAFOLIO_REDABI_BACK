using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Index("cCURP", Name = "UQ_Productores_CURP", IsUnique = true)]
public partial class REDABI_Productore
{
    [Key]
    public int iCveProductor { get; set; }

    public int iCveComunidad { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string cCURP { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string cNombre { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string cPrimerApellido { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? cSegundoApellido { get; set; }

    public int? iCveSexo { get; set; }

    [Column(TypeName = "date")]
    public DateTime dFechaIngreso { get; set; }

    public bool bDatosVerificados { get; set; }

    public bool? bPuebloIndigena { get; set; }

    public int? iCvePuebloIndigena { get; set; }

    public bool? bHablaLengua { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cLocalidad { get; set; } = null!;

    [StringLength(9)]
    [Unicode(false)]
    public string? cClaveGeo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? cTelefonoMovil { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cEmail { get; set; }

    public bool? bActivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public int? iFolioAnexo { get; set; }

    public bool bExpedienteCompletoTecnico { get; set; }

    public DateTime? dFechaCarta { get; set; }
    public DateTime? dFechaSolicitud { get; set; }
    public string? cNumIdentificacion { get; set; }
    public string? cDomicilio { get; set; }
    public string? cNumero { get; set; }
    public int? iCP { get; set; }

    [InverseProperty("iCveProductorNavigation")]
    public virtual ICollection<REDABI_Parcela> REDABI_Parcelas { get; set; } = new List<REDABI_Parcela>();

    [ForeignKey("iCveEntidadFederativa, iCveMunicipio")]
    [InverseProperty("REDABI_Productores")]
    public virtual CatMunicipio? iCve { get; set; }

    [ForeignKey("iCveComunidad")]
    [InverseProperty("REDABI_Productores")]
    public virtual REDABI_ComunidadesMilpera? iCveComunidadNavigation { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_Productores")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCveLenguaIndigena")]
    [InverseProperty("REDABI_Productores")]
    public virtual REDABI_CatLenguaIndigena? iCveLenguaIndigenaNavigation { get; set; }

    [ForeignKey("iCvePuebloIndigena")]
    [InverseProperty("REDABI_Productores")]
    public virtual REDABI_CatGrupoIndigena? iCvePuebloIndigenaNavigation { get; set; }
}
