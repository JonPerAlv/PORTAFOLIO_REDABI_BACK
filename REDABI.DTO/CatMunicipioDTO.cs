using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class CatMunicipioDTO
{
    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public bool? bEstatus { get; set; }

    //public virtual ICollection<REDABI_Predio> REDABI_Predio { get; set; } = new List<REDABI_Predio>();

    //public virtual ICollection<REDABI_Productor> REDABI_Productor { get; set; } = new List<REDABI_Productor>();
}


