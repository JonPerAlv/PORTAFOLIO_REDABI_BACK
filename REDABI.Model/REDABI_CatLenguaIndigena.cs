using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Table("REDABI_CatLenguaIndigena")]
public partial class REDABI_CatLenguaIndigena
{
    [Key]
    public int iCveLenguaIndigena { get; set; }

    [StringLength(50)]
    public string? cDescLenguaIndigena { get; set; }

    [Required]
    public bool? bActivo { get; set; }

    [InverseProperty("iCveLenguaIndigenaNavigation")]
    public virtual ICollection<REDABI_Productore> REDABI_Productores { get; set; } = new List<REDABI_Productore>();
}
