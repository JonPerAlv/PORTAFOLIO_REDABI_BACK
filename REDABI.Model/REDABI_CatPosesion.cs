using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatPosesion")]
public partial class REDABI_CatPosesion
{
    [Key]
    public int iCvePosesion { get; set; }

    [StringLength(200)]
    public string cDescPosesion { get; set; } = null!;

    public bool? bActivo { get; set; }
}
