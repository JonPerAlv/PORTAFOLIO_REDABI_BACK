using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class MIG_UsuariosDTO
{
    public int? iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cCURP { get; set; }

    public int? iCveRol { get; set; }

    public string? cUsuario { get; set; }
    public string? cNombrePersona { get; set; }

    public string? cPassword { get; set; }

    public string? cEmail { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
    public bool? bHabilitado2FA { get; set; }
    public int? iCveUsuarioModifica { get; set; }

    //public virtual ICollection<MIG_UsuariosAcceso> MIG_UsuariosAcceso { get; set; } = new List<MIG_UsuariosAcceso>();

    //public virtual ICollection<REDABI_ECA_PRODUCTOR> REDABI_ECA_PRODUCTORiCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_ECA_PRODUCTOR>();

    //public virtual ICollection<REDABI_ECA_PRODUCTOR> REDABI_ECA_PRODUCTORiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_ECA_PRODUCTOR>();

    //public virtual ICollection<REDABI_ECA> REDABI_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_ECA>();

    //public virtual ICollection<REDABI_ECA> REDABI_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_ECA>();

    //public virtual ICollection<REDABI_Predio> REDABI_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_Predio>();

    //public virtual ICollection<REDABI_Predio> REDABI_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_Predio>();

    //public virtual ICollection<REDABI_Productor_Predio> REDABI_Productor_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_Productor_Predio>();

    //public virtual ICollection<REDABI_Productor_Predio> REDABI_Productor_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_Productor_Predio>();

    //public virtual REDABI_Productor? REDABI_ProductoriCveProductorNavigation { get; set; }

    //public virtual ICollection<REDABI_Productor> REDABI_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_Productor>();

    //public virtual ICollection<REDABI_Productor> REDABI_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_Productor>();

    //public virtual ICollection<REDABI_Tecnico_ECA> REDABI_Tecnico_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_Tecnico_ECA>();

    //public virtual ICollection<REDABI_Tecnico_ECA> REDABI_Tecnico_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_Tecnico_ECA>();

    //public virtual ICollection<REDABI_Tecnico_Productor> REDABI_Tecnico_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<REDABI_Tecnico_Productor>();

    //public virtual ICollection<REDABI_Tecnico_Productor> REDABI_Tecnico_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<REDABI_Tecnico_Productor>();

    //public virtual MIG_CatEstatusUsuarios iCveEstatusNavigation { get; set; } = null!;

    //public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;
}


