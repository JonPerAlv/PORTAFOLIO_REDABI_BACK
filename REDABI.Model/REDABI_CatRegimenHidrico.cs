using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatRegimenHidrico")]
public partial class REDABI_CatRegimenHidrico
{
    [Key]
    public int iCveRegimenHidrico { get; set; }

    [StringLength(100)]
    public string cDescRegimenHidrico { get; set; } = null!;

    public bool bActivo { get; set; }

    [InverseProperty("iCveRegimenHidricoNavigation")]
    public virtual ICollection<REDABI_ModulosInnovacion> REDABI_ModulosInnovacions { get; set; } = new List<REDABI_ModulosInnovacion>();

    [InverseProperty("iCveRegimenHidricoNavigation")]
    public virtual ICollection<REDABI_Parcela> REDABI_Parcelas { get; set; } = new List<REDABI_Parcela>();
}
