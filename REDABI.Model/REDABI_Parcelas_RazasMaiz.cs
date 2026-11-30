using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_Parcelas_RazasMaiz
{
    [Key]
    public int iCveParcelaRazaMaiz { get; set; }

    public int iCveParcela { get; set; }

    public int iCveRazaMaiz { get; set; }

    [ForeignKey("iCveParcela")]
    [InverseProperty("REDABI_Parcelas_RazasMaizs")]
    public virtual REDABI_Parcela? iCveParcelaNavigation { get; set; }

    [ForeignKey("iCveRazaMaiz")]
    [InverseProperty("REDABI_Parcelas_RazasMaiz")]
    public virtual REDABI_CatRazaMaiz? iCveRazaMaizNavigation { get; set; }
}
