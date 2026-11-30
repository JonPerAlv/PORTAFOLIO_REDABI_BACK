using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_HistorialMigracionProductor")]
public partial class REDABI_HistorialMigracionProductor
{
    [Key]
    public int iCveHistorial { get; set; }

    public int iCveProductor { get; set; }

    public int iCveTecnicoAnterior { get; set; }

    public int iCveTecnicoNuevo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dFechaCambio { get; set; }

    public int iCveUsuarioCambio { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? cMotivo { get; set; }

    [ForeignKey("iCveTecnicoAnterior")]
    [InverseProperty("REDABI_HistorialMigracionProductoriCveTecnicoAnteriorNavigations")]
    public virtual REDABI_Tecnico iCveTecnicoAnteriorNavigation { get; set; } = null!;

    [ForeignKey("iCveTecnicoNuevo")]
    [InverseProperty("REDABI_HistorialMigracionProductoriCveTecnicoNuevoNavigations")]
    public virtual REDABI_Tecnico iCveTecnicoNuevoNavigation { get; set; } = null!;

    [ForeignKey("iCveUsuarioCambio")]
    [InverseProperty("REDABI_HistorialMigracionProductors")]
    public virtual MIG_Usuario iCveUsuarioCambioNavigation { get; set; } = null!;
}
