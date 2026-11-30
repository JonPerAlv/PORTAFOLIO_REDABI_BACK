using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_Parcela
{
    [Key]
    public int iCveParcela { get; set; }

    public int? iCveProductor { get; set; }

    public int? iCveComunidad { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombrePredio { get; set; }

    [Column(TypeName = "decimal(10, 4)")]
    public decimal dSuperficie { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cLocalidad { get; set; } = null!;

    [StringLength(9)]
    [Unicode(false)]
    public string? cClaveGeo { get; set; }

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLatitud { get; set; }

    [Column(TypeName = "decimal(12, 9)")]
    public decimal dLongitud { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? dAltitud { get; set; }

    public int? iCvePosesion { get; set; }

    public int? iCveTopoforma { get; set; }

    public int? iCveTipoSuelo { get; set; }

    public int? iCveRegimenHidrico { get; set; }

    public int? iCveCicloAgricola { get; set; }

    public int? iCveSistemaCultivo { get; set; }

    public int? iPorcentajeMaizNativo { get; set; }

    public int? iPorcentajeMaizHibrido { get; set; }

    public bool? bActivo { get; set; }

    public int? iCvePersonasDependen { get; set; }
    
    public int? iCveMesesProduccion { get; set; }
    
    public bool? bVendeProduccion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? cClaveMAIC { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public bool? bPredioVegetacionNatural { get; set; }

    public int? iCveInstrumentoAcreditaPosesion { get; set; }

    public int? iCveEstadoTerreno { get; set; }  

    public bool? bParcelaDentroCobertura { get; set; }

    public bool? bParcelaExiste { get; set; }

    public bool? bSuperficieCorresponde { get; set; }

    public bool? bParcelaDestinaMaiz { get; set; }

    public bool? bPersonaDesarrollaActividades { get; set; }

    public bool? bFotografias { get; set; }

    public bool? bCroquis { get; set; }

    public bool? bPoligono { get; set; }

    public int? iNumeroEvidencias { get; set; }

    public string? cObservaciones { get; set; }

    public bool? bInformacionVerificada { get; set; }

    public bool? bInconsistencias { get; set; }

    public bool? bRequiereInformacion { get; set; }
    public string? cOtroTipoContrato { get; set; }
    public string? cOtroRegimenPosesion { get; set; }

    [InverseProperty("iCveParcelaNavigation")]
    public virtual ICollection<REDABI_Parcelas_CultivosAsociado> REDABI_Parcelas_CultivosAsociados { get; set; } = new List<REDABI_Parcelas_CultivosAsociado>();

    [InverseProperty("iCveParcelaNavigation")]
    public virtual ICollection<REDABI_Parcelas_Variedade> REDABI_Parcelas_Variedades { get; set; } = new List<REDABI_Parcelas_Variedade>();

    [InverseProperty("iCveParcelaNavigation")]
    public virtual ICollection<REDABI_Parcelas_RazasMaiz> REDABI_Parcelas_RazasMaizs { get; set; } = new List<REDABI_Parcelas_RazasMaiz>();

    [ForeignKey("iCveEntidadFederativa, iCveMunicipio")]
    [InverseProperty("REDABI_Parcelas")]
    public virtual CatMunicipio? iCve { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_Parcelas")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCveProductor")]
    [InverseProperty("REDABI_Parcelas")]
    public virtual REDABI_Productore? iCveProductorNavigation { get; set; }

    [ForeignKey("iCveComunidad")]
    [InverseProperty("REDABI_Parcelas")]
    public virtual REDABI_ComunidadesMilpera? iCveComunidadNavigation { get; set; }

    [ForeignKey("iCveRegimenHidrico")]
    [InverseProperty("REDABI_Parcelas")]
    public virtual REDABI_CatRegimenHidrico? iCveRegimenHidricoNavigation { get; set; }
}
