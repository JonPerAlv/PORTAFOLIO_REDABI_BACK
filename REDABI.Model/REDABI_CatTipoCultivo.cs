using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatTipoCultivo")]
public partial class REDABI_CatTipoCultivo
{
    [Key]
    public int iCveTipoCultivo { get; set; }

    public string cDescTipoCultivo { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
