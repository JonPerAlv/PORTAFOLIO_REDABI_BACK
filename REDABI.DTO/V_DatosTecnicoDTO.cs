using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class V_DatosTecnicoDTO
{
    public int? iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public string? cDescEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public string? cDescMunicipio_Part { get; set; }



    public string? cLocalidad { get; set; }

    public int? iCveTecnicoCargo { get; set; }

    public string? cDescCargoTecnico { get; set; }

    public int? iCvePerfilAcademico { get; set; }

    public string? cDescPerfilAcademico { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string? cCURP { get; set; }

    public string? cTelefono { get; set; }

    public string? cEmail { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public string? cDescEstatusOperacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public string? cDescLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public string? cDescGrupoIndigena { get; set; }

    // --- NUEVOS CAMPOS ---
    
    public int? iCvePuesto { get; set; }
    public string? cDescPuesto { get; set; }
    public int? iCveUniversidad { get; set; }
    public string? cDescUniversidad { get; set; }
    public int? iCveEntidadFederativa_Univ { get; set; }

    public int? iCveEntidadFederativa_Nacimiento { get; set; }
    public string? cDescEntidadFederativa_Nacimiento { get; set; }

    public int? iCveGradoAcademico { get; set; }
    public string? cDescGradoAcademico { get; set; }

    public int? iCveEstatusAcademico { get; set; }
    public string? cDescEstatusAcademico { get; set; }

    public string? cSedeLaboral { get; set; }

    public bool? bHablaLenguaIndigena { get; set; }
    public string? cVarianteLengua { get; set; }
}

