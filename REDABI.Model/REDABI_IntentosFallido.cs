using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_IntentosFallido
{
    [Key]
    public int iCveIntentoFallido { get; set; }

    [StringLength(100)]
    public string cUsuario { get; set; } = null!;

    [StringLength(50)]
    public string? cIP { get; set; }

    public int? iCantidadIntentos { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaPrimerIntento { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimoIntento { get; set; }

    public bool? bBloqueado { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaDesbloqueo { get; set; }

    [StringLength(100)]
    public string? cTokenDesbloqueo { get; set; }
}
