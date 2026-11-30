namespace REDABI.DTO
{
    public class REDABI_DashboardDetalleDTO
    {
        public int iCveEntidadFederativa { get; set; }
        public string cDescEntidadFederativa { get; set; }
        public int bEsAgrupacion { get; set; }
        public int TecnicosActivos { get; set; }
        public int MunicipiosCubiertos { get; set; }
        public int ComunidadesIniciales { get; set; }
        public int ComunidadesGestion { get; set; }
        public int ProductoresIniciales { get; set; }
        public int ProductoresGestion { get; set; }
        public decimal PromComunidadesPorTecnico { get; set; }
    }
}
