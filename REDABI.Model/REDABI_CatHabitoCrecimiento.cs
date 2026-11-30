using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatHabitoCrecimiento")]
public partial class REDABI_CatHabitoCrecimiento
{
    [Key]
    public int iCveHabitoCrecimiento { get; set; }

    [StringLength(200)]
    public string cDescHabitoCrecimiento { get; set; } = null!;

    public bool? bActivo { get; set; }
}
