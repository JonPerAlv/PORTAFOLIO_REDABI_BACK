using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatCultivoPredominante")]
public partial class REDABI_CatCultivoPredominante
{
    [Key]
    public int iCveCultivoPredominante { get; set; }

    public string cDescCultivoPredominante { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_ComunidadesMilperas> REDABI_ComunidadesMilperas { get; set; } = new List<REDABI_ComunidadesMilperas>();
}
