using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_Parcelas_Variedade
{
    [Key]
    public int iCveParcelaVariedad { get; set; }

    public int iCveParcela { get; set; }

    public bool bEsHibrido { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string cNombreLocal { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string cColorGrano { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal dKgSiembra { get; set; }

    public int iPorcentajeAutoconsumo { get; set; }

    public int iPorcentajeVenta { get; set; }

    public bool? bActivo { get; set; }
    public int iCveTipoCultivo { get; set; }
    public string? cOtroCultivo { get; set; }

    [ForeignKey("iCveParcela")]
    [InverseProperty("REDABI_Parcelas_Variedades")]
    public virtual REDABI_Parcela? iCveParcelaNavigation { get; set; }
}
