using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_Tecnico")]
[Index("iCveEstatusOperacion", Name = "IX_PRONAT_Tecnico_Estatus")]
[Index("iCveEstatusOperacion", "iCveTecnico", Name = "IX_PRONAT_Tecnico_Estatus_Covering")]
[Index("iCveEntidadFederativa", "iCveTecnico", Name = "IX_PRONAT_Tecnico_Filtros")]
public partial class REDABI_Tecnico
{
    [Key]
    public int iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveTecnicoCargo { get; set; }

    public int? iCvePerfilAcademico { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cPrimerApellido { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cSegundoApellido { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombre { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? cCURP { get; set; }

    [StringLength(20)]
    public string? cTelefono { get; set; }

    [StringLength(100)]
    public string cEmail { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimaActualizacion { get; set; }

    [StringLength(200)]
    public string? cLocalidad { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public bool? bValidado { get; set; }

    public int? iCveEntidadFederativa_Nacimiento { get; set; }

    public int? iCveGradoAcademico { get; set; }

    public int? iCveEstatusAcademico { get; set; }

    [StringLength(200)]
    public string? cSedeLaboral { get; set; }

    public bool? bHablaLenguaIndigena { get; set; }

    public int? iCvePuesto { get; set; }

    public int? iCveUniversidad { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cVarianteLengua { get; set; }

    public int? iCveEntidadFederativa_Univ { get; set; }

    [InverseProperty("iCveTecnicoNavigation")]
    public virtual ICollection<REDABI_ComunidadesMilpera> REDABI_ComunidadesMilperas { get; set; } = new List<REDABI_ComunidadesMilpera>();

    [InverseProperty("iCveTecnicoAnteriorNavigation")]
    public virtual ICollection<REDABI_HistorialMigracionProductor> REDABI_HistorialMigracionProductoriCveTecnicoAnteriorNavigations { get; set; } = new List<REDABI_HistorialMigracionProductor>();

    [InverseProperty("iCveTecnicoNuevoNavigation")]
    public virtual ICollection<REDABI_HistorialMigracionProductor> REDABI_HistorialMigracionProductoriCveTecnicoNuevoNavigations { get; set; } = new List<REDABI_HistorialMigracionProductor>();

    [ForeignKey("iCveEntidadFederativa, iCveMunicipio")]
    [InverseProperty("REDABI_Tecnicos")]
    public virtual CatMunicipio? iCve { get; set; }

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("REDABI_Tecnicos")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCvePerfilAcademico")]
    [InverseProperty("REDABI_Tecnicos")]
    public virtual Cat_PerfilAcademico? iCvePerfilAcademicoNavigation { get; set; }

    [ForeignKey("iCveUsuarioRegistro")]
    [InverseProperty("REDABI_TecnicoiCveUsuarioRegistroNavigations")]
    public virtual MIG_Usuario? iCveUsuarioRegistroNavigation { get; set; }

    [ForeignKey("iCveUsuarioUltimaActualizacion")]
    [InverseProperty("REDABI_TecnicoiCveUsuarioUltimaActualizacionNavigations")]
    public virtual MIG_Usuario? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
