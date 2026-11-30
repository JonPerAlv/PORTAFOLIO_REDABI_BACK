using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatTopoforma")]
public partial class REDABI_CatTopoforma
{
    [Key]
    public int iCveTopoforma { get; set; }

    [StringLength(200)]
    public string cDescTopoforma { get; set; } = null!;

    public bool? bActivo { get; set; }
}
