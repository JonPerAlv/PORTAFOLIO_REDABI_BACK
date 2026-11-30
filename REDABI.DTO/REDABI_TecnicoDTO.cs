using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_TecnicoDTO
{
    public int? iCveTecnico { get; set; }


    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveTecnicoCargo { get; set; }

    public int? iCvePerfilAcademico { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string? cCURP { get; set; }

    public string? cTelefono { get; set; }

    public string? cEmail { get; set; }

    public int? iEdad { get; set; }


    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public bool? bHablaLenguaIndigena { get; set; }

    public string? cVarianteLengua { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }


    public int? iCveEntidadFederativa_Nacimiento { get; set; }

    public int? iCveGradoAcademico { get; set; }

    public int? iCveEstatusAcademico { get; set; }

    public string? cSedeLaboral { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    // Filtros adicionales usados por reportes y consultas
    public int? iCveInstrumentoProgramacion { get; set; }
    public int? iCveCatEstatusAsignacion { get; set; }

    // Par�metros de paginaci�n y ordenamiento server-side
    public int? iStartRow { get; set; }
    public int? iPageSize { get; set; }
    public string? sSortColumn { get; set; }
    public string? sSortDirection { get; set; }

    // Filtros adicionales para b�squeda
    public string? cFiltroTecnico { get; set; }
    public string? cFiltroProductor { get; set; }
    public string? cFiltroEstado { get; set; }
    public string? cFiltroMunicipio { get; set; }
    public int? iAnioCiclo { get; set; }
    public int? iMesCiclo { get; set; }
    public string? cFiltroAsignacion { get; set; }

    public string? cLocalidad { get; set; }
    
    public string? cMotivoBaja { get; set; }

    public string? cRFC { get; set; }
    public string? cNSS { get; set; }
    public int? iCvePuesto { get; set; }
    public int? iCveUniversidad { get; set; }
    public int? iCveEntidadFederativa_Univ { get; set; }

    // public virtual ICollection<REDABI_Tecnico_ECA> REDABI_Tecnico_ECA { get; set; } = new List<REDABI_Tecnico_ECA>();

    // public virtual ICollection<REDABI_Tecnico_ProductorDTO> REDABI_Tecnico_Productor { get; set; } = new List<REDABI_Tecnico_ProductorDTO>();

    // public virtual REDABI_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    // public virtual REDABI_CatCargoTecnico? iCveTecnicoCargoNavigation { get; set; }
}



