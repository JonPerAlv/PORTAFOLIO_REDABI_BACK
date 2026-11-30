using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REDABI.Model;

[Index("iCveTecnico", Name = "IX_MIG_Usuarios__iCveTecnico")]
[Index("cUsuario", "cPassword", Name = "IX_MIG_Usuarios_cUsuario_cPassword")]
public partial class MIG_Usuario
{
    [Key]
    public int iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int iCveRol { get; set; }

    [StringLength(200)]
    public string? cUsuario { get; set; }

    [StringLength(200)]
    public string? cPassword { get; set; }

    [StringLength(200)]
    public string? cEmail { get; set; }

    public int iCveEstatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaRegistro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dFechaUltimaActualizacion { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? cNombrePersona { get; set; }

    [InverseProperty("iCveUsuarioRegistroNavigation")]
    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacioniCveUsuarioRegistroNavigations { get; set; } = new List<MIG_RolOperacion>();

    [InverseProperty("iCveUsuarioUltimaActualizacionNavigation")]
    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacioniCveUsuarioUltimaActualizacionNavigations { get; set; } = new List<MIG_RolOperacion>();

    [InverseProperty("iCveUsuarioNavigation")]
    public virtual ICollection<MIG_UsuariosAcceso> MIG_UsuariosAccesos { get; set; } = new List<MIG_UsuariosAcceso>();

    [InverseProperty("iCveUsuarioNavigation")]
    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioNavigations { get; set; } = new List<MIG_UsuariosDetalle>();

    [InverseProperty("iCveUsuarioRegistroNavigation")]
    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioRegistroNavigations { get; set; } = new List<MIG_UsuariosDetalle>();

    [InverseProperty("iCveUsuarioUltimaActualizacionNavigation")]
    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioUltimaActualizacionNavigations { get; set; } = new List<MIG_UsuariosDetalle>();

    [InverseProperty("iCveUsuarioCambioNavigation")]
    public virtual ICollection<REDABI_HistorialMigracionProductor> REDABI_HistorialMigracionProductors { get; set; } = new List<REDABI_HistorialMigracionProductor>();

    [InverseProperty("iCveUsuarioNavigation")]
    public virtual ICollection<REDABI_HistorialMigracione> REDABI_HistorialMigraciones { get; set; } = new List<REDABI_HistorialMigracione>();

    [InverseProperty("iCveUsuarioRegistroNavigation")]
    public virtual ICollection<REDABI_Tecnico_Verificacion> REDABI_Tecnico_Verificacions { get; set; } = new List<REDABI_Tecnico_Verificacion>();

    [InverseProperty("iCveUsuarioRegistroNavigation")]
    public virtual ICollection<REDABI_Tecnico> REDABI_TecnicoiCveUsuarioRegistroNavigations { get; set; } = new List<REDABI_Tecnico>();

    [InverseProperty("iCveUsuarioUltimaActualizacionNavigation")]
    public virtual ICollection<REDABI_Tecnico> REDABI_TecnicoiCveUsuarioUltimaActualizacionNavigations { get; set; } = new List<REDABI_Tecnico>();

    [ForeignKey("iCveEntidadFederativa")]
    [InverseProperty("MIG_Usuarios")]
    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    [ForeignKey("iCveEstatus")]
    [InverseProperty("MIG_Usuarios")]
    public virtual MIG_CatEstatusUsuario iCveEstatusNavigation { get; set; } = null!;

    [ForeignKey("iCveRol")]
    [InverseProperty("MIG_Usuarios")]
    public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;
}
