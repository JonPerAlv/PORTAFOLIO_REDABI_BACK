using System;
using System.Collections.Generic;

namespace REDABI.Model.DTO
{
    public class REDABI_CatZonaDTO
    {
        public int iCveZona { get; set; }
        public string cZona { get; set; } = null!;
        public int iCveEntidadFederativa { get; set; }
        public List<int> iCveTecnicos { get; set; } = new();
    }
}
