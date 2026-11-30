using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model
{
    [Table("REDABI_Comunidad_Documento")]
    public partial class REDABI_Comunidad_Documento
    {
        [Key]
        public int iCveComunidadDocumento { get; set; }
        public int iCveComunidad { get; set; }
        public int iCveTipoDocumentoComunidad { get; set; }
        public string cGoogleDriveFileId { get; set; } = null!;
        public string cNombreOriginalArchivo { get; set; } = null!;
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public bool? bActivo { get; set; }
    }
}
