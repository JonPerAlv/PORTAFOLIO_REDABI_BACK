using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_Parcelas_CultivosAsociado
{
    [Key]
    public int iCveParcelaCultivoAsociado { get; set; }

    public int iCveParcela { get; set; }

    public bool bFrijol { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombreLocalFrijol { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? cColorGranoFrijol { get; set; }

    public int? iCveHabitoCrecimientoFrijol { get; set; }

    public bool bCalabaza { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombreLocalCalabaza { get; set; }

    public int? iCveColorCalabaza { get; set; }

    public bool bChile { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombreLocalChile { get; set; }

    public bool bOtros { get; set; }

    public int? iCveRazaCalabaza { get; set; }

    public bool bQuelites { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombreComunQuelite { get; set; }

    public bool? bActivo { get; set; }

    [ForeignKey("iCveParcela")]
    [InverseProperty("REDABI_Parcelas_CultivosAsociados")]
    public virtual REDABI_Parcela? iCveParcelaNavigation { get; set; }
}
