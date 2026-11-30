using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class MIG_RolOperacionDTO
{
    public int? iCveRolOperacion { get; set; }

    public int? iCveRol { get; set; }

    public int? iCvePagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    //public virtual MIG_CatPagina iCvePaginaNavigation { get; set; } = null!;

    //public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;
}

