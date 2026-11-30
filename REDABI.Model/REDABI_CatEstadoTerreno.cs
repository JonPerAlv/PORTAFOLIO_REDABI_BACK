using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatEstadoTerreno")]
public partial class REDABI_CatEstadoTerreno
{
    [Key]
    public int iCveEstadoTerreno { get; set; }

    public string cDescEstadoTerreno { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<REDABI_Parcelas> REDABI_Parcelas { get; set; } = new List<REDABI_Parcelas>();
}
