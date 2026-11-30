using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class CatEntidadFederativaDTO
{
    public int? iCveEntidadFederativa { get; set; }

    public int? iOrden { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public bool? bEstatus { get; set; }

    //public virtual ICollection<REDABI_CatRegionEntidad> REDABI_CatRegionEntidad { get; set; } = new List<REDABI_CatRegionEntidad>();

    //public virtual ICollection<REDABI_Predio> REDABI_Predio { get; set; } = new List<REDABI_Predio>();

    //public virtual ICollection<REDABI_Productor> REDABI_Productor { get; set; } = new List<REDABI_Productor>();
}


