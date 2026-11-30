using System.Collections.Generic;

namespace REDABI.Model.DTO
{
    public class REDABI_DashboardRastreoDTO
    {
        public List<REDABI_RastreoComunidadDTO> Comunidades { get; set; } = new();
        public List<REDABI_RastreoProductorDTO> Productores { get; set; } = new();
    }
}
