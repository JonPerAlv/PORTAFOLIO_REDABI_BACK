using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_Config2FA")]
public partial class REDABI_Config2FA
{
    [Key]
    public int iCveConfig2FA { get; set; }

    public int iCveUsuario { get; set; }

    public bool? bHabilitado { get; set; }

    [StringLength(100)]
    public string? cSecretKey { get; set; }

    public bool? bVerificado { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaActivacion { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimoUso { get; set; }

    public int? iIntentosVerificacion { get; set; }
}
