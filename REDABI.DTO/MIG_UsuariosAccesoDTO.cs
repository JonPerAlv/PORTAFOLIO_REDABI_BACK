using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class MIG_UsuariosAccesoDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveUsuario { get; set; }

    public DateTime? dFechaUltimoAcceso { get; set; }

    public string? Token { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveEstatus { get; set; }

    public int? iCveRol { get; set; }

    public string? cDescRol { get; set; }

    public string? cUsuario { get; set; }

    public string? cNombrePersona { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }


    //public virtual MIG_Usuarios iCveUsuarioNavigation { get; set; } = null!;
}

