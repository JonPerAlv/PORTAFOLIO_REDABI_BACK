using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_BitacoraAcceso
{
    [Key]
    public int iCveBitacoraAcceso { get; set; }

    public int? iCveUsuario { get; set; }

    [StringLength(100)]
    public string? cUsuario { get; set; }

    [StringLength(50)]
    public string? cIP { get; set; }

    [StringLength(500)]
    public string? cUserAgent { get; set; }

    public int? iTipoMovimiento { get; set; }

    [StringLength(500)]
    public string? cDescripcion { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    public bool? bExitoso { get; set; }
}
