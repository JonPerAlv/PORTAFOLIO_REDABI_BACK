using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_Tecnico_UbicacionesAdicionale
{
    [Key]
    public int iCveTecnicoUbicacion { get; set; }

    public int iCveTecnico { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? cLocalidad { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? cNombreComunidadMilpera { get; set; }

    public int? iNumeroProductores { get; set; }

    [Required]
    public bool? bActivo { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimaActualizacion { get; set; }
}
