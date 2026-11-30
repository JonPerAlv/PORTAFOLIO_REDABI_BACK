using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_CatTipoSuelo")]
public partial class REDABI_CatTipoSuelo
{
    [Key]
    public int iCveTipoSuelo { get; set; }

    [StringLength(200)]
    public string cDescTipoSuelo { get; set; } = null!;

    public bool? bActivo { get; set; }
}
