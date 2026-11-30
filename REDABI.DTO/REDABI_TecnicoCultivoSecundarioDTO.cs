using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_TecnicoCultivoSecundarioDTO
{
    public int iCveRegistro { get; set; }
    public int iCveTecnico { get; set; }
    public int iCveCategoriaCultivo { get; set; }
    public int iCveCultivoSistema { get; set; }
    public bool bActivo { get; set; }
    public int? iCveUsuarioRegistro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public int? iCveUsuarioUltimaActualizacion { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }

public string? cDescCategoriaCultivo { get; set; }
    public string? cDescCultivoSistema { get; set; }




    //public virtual ICollection<REDABI_Predio> REDABI_Predio { get; set; } = new List<REDABI_Predio>();

    //public virtual ICollection<REDABI_Productor> REDABI_Productor { get; set; } = new List<REDABI_Productor>();
}



