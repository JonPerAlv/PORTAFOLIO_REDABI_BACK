using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model;

[Table("REDABI_Productor_Programa")]
public partial class REDABI_ProductorPrograma
{
    public int iCveProductor { get; set; }

    public int iCvePrograma { get; set; }

    public string? cDescripcionOtro { get; set; }

    public bool? bActivo { get; set; }

    [ForeignKey("iCvePrograma")]
    public virtual REDABI_Programa? iCveProgramaNavigation { get; set; }
}
