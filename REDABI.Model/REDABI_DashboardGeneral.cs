using System;

namespace REDABI.Model
{
    public class REDABI_DashboardGeneral
    {
        public int MunicipiosCubiertos { get; set; }
        public int TecnicosActivos { get; set; }
        public int TecnicosHombres { get; set; }
        public int TecnicosMujeres { get; set; }
        public int TecnicosLenguaIndigena { get; set; }
        public int ComunidadesIniciales { get; set; }
        public int ComunidadesGestion { get; set; }
        public int ProductoresIniciales { get; set; }
        public int ProductoresGestion { get; set; }
        public decimal PorcentajeComunidades { get; set; }
        public decimal PorcentajeProductores { get; set; }
        public decimal PromComunidadesPorMunicipio { get; set; }
        public decimal PromProductoresPorComunidad { get; set; }
    }
}
