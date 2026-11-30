using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model
{
    [Table("REDABI_CatTipoDocumento")]
    public partial class REDABI_CatTipoDocumento
    {
        [Key]
        public int iCveTipoDocumento { get; set; }
        public string cDescTipoDocumento { get; set; } = null!;
        public bool? bActivo { get; set; }
    }
}
