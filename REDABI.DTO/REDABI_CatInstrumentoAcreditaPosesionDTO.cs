using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_CatInstrumentoAcreditaPosesionDTO
{
    public int iCveInstrumentoAcreditaPosesion { get; set; }

    public string cDescInstrumentoAcreditaPosesion { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
