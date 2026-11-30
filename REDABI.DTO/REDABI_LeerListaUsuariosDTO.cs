using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class REDABI_LeerListaUsuariosDTO
{
    public int? iCveUsuario { get; set; }
    public int? iCveTecnico { get; set; }
    public string? cPrimerApellido { get; set; }
    public string? cSegundoApellido { get; set; }
    public string? cNombre { get; set; }
    public string? cCURP { get; set; }
    public int? iCveEntidadFederativa { get; set; }
    public string? cDescEntidadFederativa { get; set; }
    public int? iCveRol { get; set; }
    public string? cDescRol { get; set; }
    public string? cUsuario { get; set; }
    public string? cEmail { get; set; }
    public int? iCveEstatus { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }


}


