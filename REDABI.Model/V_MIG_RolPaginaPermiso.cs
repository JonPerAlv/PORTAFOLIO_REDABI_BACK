using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Keyless]
public partial class V_MIG_RolPaginaPermiso
{
    public int iCveRol { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cDescRol { get; set; }

    public int? iCveEstatusRol { get; set; }

    public int? iCveHerramienta { get; set; }

    [StringLength(200)]
    public string? cDescHerramienta { get; set; }

    public bool? bActivoHerramienta { get; set; }

    public int? iCvePagina { get; set; }

    [StringLength(200)]
    public string? cRuta { get; set; }

    public bool? bActivoPagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }
}
