using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_TokensVerificacion")]
public partial class REDABI_TokensVerificacion
{
    [Key]
    public int iCveTokenVerificacion { get; set; }

    public int iCveUsuario { get; set; }

    [StringLength(255)]
    public string cToken { get; set; } = null!;

    public int? iTipoToken { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaExpiracion { get; set; }

    public bool? bUsado { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUso { get; set; }

    [StringLength(50)]
    public string? cIP { get; set; }
}
