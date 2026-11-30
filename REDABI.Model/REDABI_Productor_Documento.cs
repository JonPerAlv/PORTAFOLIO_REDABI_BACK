using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model
{
    [Table("REDABI_Productor_Documento")]
    public partial class REDABI_Productor_Documento
    {
        [Key]
        public int iCveProductorDocumento { get; set; }
        public int iCveProductor { get; set; }
        public int iCveTipoDocumento { get; set; }
        public string cGoogleDriveFileId { get; set; } = null!;
        public string cNombreOriginalArchivo { get; set; } = null!;
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public bool? bActivo { get; set; }
    }
}
