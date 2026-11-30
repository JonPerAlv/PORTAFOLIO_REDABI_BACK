namespace REDABI.Model.DTO
{
    public class ValidarDocumentoDTO
    {
        public int IdDocumento { get; set; }
        public bool? BValidado { get; set; }
        public int IdUsuario { get; set; }
        public string? Observaciones { get; set; }
        public string? cTipoValidacion { get; set; }
    }
}
