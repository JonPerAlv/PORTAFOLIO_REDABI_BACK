using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_CatTipoCultivoDTO
{
    public int iCveTipoCultivo { get; set; }

    public string cDescTipoCultivo { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
