using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_Tecnico_Verificacion")]
public partial class REDABI_Tecnico_Verificacion
{
    [Key]
    public int iCveRegistro { get; set; }

    public int iCveTecnico { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaRegistro { get; set; }

    [ForeignKey("iCveUsuarioRegistro")]
    [InverseProperty("REDABI_Tecnico_Verificacions")]
    public virtual MIG_Usuario? iCveUsuarioRegistroNavigation { get; set; }
}
