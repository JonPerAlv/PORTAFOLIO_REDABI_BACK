using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_HistorialMigracione
{
    [Key]
    public int iCveHistorial { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string cTipoEntidad { get; set; } = null!;

    public int iCveEntidadReferencia { get; set; }

    public int iCveOrigen { get; set; }

    public int iCveDestino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaMigracion { get; set; }

    public int iCveUsuario { get; set; }

    [StringLength(500)]
    public string? cMotivo { get; set; }

    [StringLength(200)]
    public string? cReferenciaTexto { get; set; }

    [ForeignKey("iCveUsuario")]
    [InverseProperty("REDABI_HistorialMigraciones")]
    public virtual MIG_Usuario iCveUsuarioNavigation { get; set; } = null!;
}
