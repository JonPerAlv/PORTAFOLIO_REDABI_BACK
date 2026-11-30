namespace REDABI.DTO
{
    public class REDABI_ParcelaProductorComunidadDTO
    {
        public int iCveParcela { get; set; }
        public int iCveProductor { get; set; }
        public string? cNombrePredio { get; set; }
        public decimal dSuperficie { get; set; }
        public decimal dLatitud { get; set; }
        public decimal dLongitud { get; set; }
        public string? cLocalidad { get; set; }
        public string? cClaveMAIC { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cCURP { get; set; }
    }
}
