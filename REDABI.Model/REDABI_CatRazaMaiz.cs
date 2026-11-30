using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

public partial class REDABI_CatRazaMaiz
{
    [Key]
    public int iCveRazaMaiz { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string cDescRazaMaiz { get; set; } = null!;

    public bool bActivo { get; set; }

    [InverseProperty("iCveRazaMaizNavigation")]
    public virtual ICollection<REDABI_Parcelas_RazasMaiz> REDABI_Parcelas_RazasMaiz { get; set; } = new List<REDABI_Parcelas_RazasMaiz>();
}
