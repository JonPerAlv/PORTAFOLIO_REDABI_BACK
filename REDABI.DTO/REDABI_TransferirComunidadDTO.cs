namespace REDABI.DTO
{
    public class REDABI_TransferirComunidadDTO
    {
        public int iCveComunidad { get; set; }
        public int iCveTecnicoDestino { get; set; }
        public int iCveUsuarioCambio { get; set; }
        public string cMotivo { get; set; } = string.Empty;
    }
}
