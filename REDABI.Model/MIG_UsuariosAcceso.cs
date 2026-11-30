using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("MIG_UsuariosAcceso")]
public partial class MIG_UsuariosAcceso
{
    [Key]
    public int iCveRegistro { get; set; }

    public int iCveUsuario { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaUltimoAcceso { get; set; }

    [ForeignKey("iCveUsuario")]
    [InverseProperty("MIG_UsuariosAccesos")]
    public virtual MIG_Usuario iCveUsuarioNavigation { get; set; } = null!;
}
