using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_Programa")]
public partial class REDABI_Programa
{
    [Key]
    public int iCvePrograma { get; set; }

    [StringLength(200)]
    public string cDescPrograma { get; set; } = null!;

    public bool? bActivo { get; set; }
}
