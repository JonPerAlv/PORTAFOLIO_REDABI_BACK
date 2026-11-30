namespace REDABI.DTO
{
    /// <summary>
    /// DTO para cambio de contraseña por parte del administrador
    /// </summary>
    public class AdminCambiarPasswordDTO
    {
        /// <summary>
        /// ID del usuario al que se le cambiará la contraseña
        /// </summary>
        public int iCveUsuario { get; set; }

        /// <summary>
        /// Nueva contraseña (vacío para usar la contraseña por defecto)
        /// </summary>
        public string? cNuevaPassword { get; set; }

        /// <summary>
        /// ID del usuario administrador que realiza el cambio
        /// </summary>
        public int iCveUsuarioAdmin { get; set; }
    }
}
