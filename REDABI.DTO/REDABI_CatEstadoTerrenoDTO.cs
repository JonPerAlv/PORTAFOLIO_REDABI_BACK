using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_CatEstadoTerrenoDTO
{
    public int iCveEstadoTerreno { get; set; }

    public string cDescEstadoTerreno { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
