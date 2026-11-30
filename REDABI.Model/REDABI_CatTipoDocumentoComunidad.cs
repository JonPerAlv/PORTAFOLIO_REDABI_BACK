using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model
{
    [Table("REDABI_CatTipoDocumentoComunidad")]
    public partial class REDABI_CatTipoDocumentoComunidad
    {
        [Key]
        public int iCveTipoDocumentoComunidad { get; set; }
        public string cDescTipoDocumento { get; set; } = null!;
        public bool? bActivo { get; set; }
        public bool? bRequerido { get; set; }
    }
}
