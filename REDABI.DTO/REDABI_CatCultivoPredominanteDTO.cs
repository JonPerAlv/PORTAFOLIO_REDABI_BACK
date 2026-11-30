using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_CatCultivoPredominanteDTO
{
    public int iCveCultivoPredominante { get; set; }

    public string cDescCultivoPredominante { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_ComunidadesMilperas> REDABI_ComunidadesMilperas { get; set; } = new List<REDABI_ComunidadesMilperas>();
}
