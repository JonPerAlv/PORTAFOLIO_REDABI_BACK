using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace REDABI.Model
{
    [Table("REDABI_Aviso")]
    public class REDABI_Aviso
    {
        [Key]
        public int iCveAviso { get; set; }

        [Required]
        [StringLength(200)]
        public string cTitulo { get; set; } = null!;

        [Required]
        public string cContenido { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? dFechaInicio { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? dFechaFin { get; set; }

        public bool bActivo { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime dFechaRegistro { get; set; }

        public int iCveUsuarioRegistro { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? dFechaUltimaActualizacion { get; set; }

        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
}
