using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_CatCultivoSistemaDTO
{
    public int? iCveCultivoSistema { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public string? cClave { get; set; }

    public bool? bActivo { get; set; }

    public string? cDescCategoriaCultivo { get; set; }
}
