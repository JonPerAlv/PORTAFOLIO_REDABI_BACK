using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class V_MIG_RolPaginaPermisosDTO
{
    public int? iCveRol { get; set; }

    public string? cDescRol { get; set; }

    public int? iCveEstatusRol { get; set; }

    public int? iCveHerramienta { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bActivoHerramienta { get; set; }

    public int? iCvePagina { get; set; }

    public string? cRuta { get; set; }

    public bool? bActivoPagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }
}

