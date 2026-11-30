using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public class REDABI_CatUniversidadDTO
{
    public int iCveUniversidad { get; set; }
    public string cDescUniversidad { get; set; } = null!;
    public string? cRazonSocial { get; set; }
    public int iCveEntidadFederativa { get; set; }
    public string? cDescEntidadFederativa { get; set; }
    public bool bActivo { get; set; }
}
