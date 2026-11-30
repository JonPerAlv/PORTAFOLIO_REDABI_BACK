using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatRegimenAgrario")]
public partial class REDABI_CatRegimenAgrario
{
    [Key]
    public int iCveRegimenAgrario { get; set; }

    [StringLength(100)]
    public string cDescRegimenAgrario { get; set; } = null!;

    public bool bActivo { get; set; }
}
