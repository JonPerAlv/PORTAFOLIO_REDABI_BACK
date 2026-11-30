using System;

namespace REDABI.DTO
{
    public class REDABI_DashboardDetalleTecnicosDTO
    {
        public int iCveTecnico { get; set; }
        public string cCURP { get; set; }
        public string cNombreCompleto { get; set; }
        public int MunicipiosCubiertos { get; set; }
        public int Comunidades { get; set; }
        public int Productores { get; set; }
        public decimal PromProductoresPorComunidad { get; set; }
    }
}
