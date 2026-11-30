using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_BitacoraMunicipio
{
    [Key]
    public int iCveBitacoraMunicipio { get; set; }

    public int iCveTecnico { get; set; }

    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    public int? iTipoMovimiento { get; set; }

    [StringLength(500)]
    public string? cJustificacion { get; set; }

    public int? iCveUsuario { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }
}
