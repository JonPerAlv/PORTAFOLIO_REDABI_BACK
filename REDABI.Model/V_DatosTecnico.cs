using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Keyless]
public partial class V_DatosTecnico
{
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

    [StringLength(200)]
    public string? cDescEntidadFederativa { get; set; }

    [StringLength(200)]
    public string? cDescMunicipio { get; set; }

    [StringLength(200)]
    public string? cDescEntidadFederativa_Nacimiento { get; set; }

    [StringLength(100)]
    public string? cDescGradoAcademico { get; set; }

    [StringLength(50)]
    public string? cDescEstatusAcademico { get; set; }

    [StringLength(200)]
    public string? cDescPerfilAcademico { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? cDescUniversidad { get; set; }

    [StringLength(50)]
    public string? cDescEstatusOperacion { get; set; }
}
