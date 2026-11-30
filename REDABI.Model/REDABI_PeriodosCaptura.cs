using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_PeriodosCaptura")]
public partial class REDABI_PeriodosCaptura
{
    [Key]
    public int iCvePeriodo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cDescPeriodo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime dFechaInicio { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaFin { get; set; }

    public bool? bActivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }
}
