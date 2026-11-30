using System;
using System.Collections.Generic;

namespace REDABI.DTO;

public partial class MIG_CatRolDTO
{
    public int? iCveRol { get; set; }

    public int? iCveEstatus { get; set; }

    public string? cDescRol { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaultimaActualizacion { get; set; }

    public int totalUsuarios { get; set; }

    //public virtual ICollection<MIG_RolOperacion> MIG_RolOperacion { get; set; } = new List<MIG_RolOperacion>();

    //public virtual ICollection<MIG_Usuarios> MIG_Usuarios { get; set; } = new List<MIG_Usuarios>();

    //public virtual MIG_CatEstatusRol? iCveEstatusNavigation { get; set; }
}

