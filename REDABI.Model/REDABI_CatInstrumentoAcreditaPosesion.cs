using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatInstrumentoAcreditaPosesion")]
public partial class REDABI_CatInstrumentoAcreditaPosesion
{
    [Key]
    public int iCveInstrumentoAcreditaPosesion { get; set; }

    public string cDescInstrumentoAcreditaPosesion { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
