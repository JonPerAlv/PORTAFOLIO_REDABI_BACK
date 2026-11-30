using System.Collections.Generic;

namespace REDABI.DTO
{
    /// <summary>
    /// Productor PSV activo de una comunidad (SP dbo.REDABI_Comunidad_SembrandoVida_Productores).
    /// Estado: "Sí" si bDeclaradoSi; "No" si tiene carta activa (iCveCartaFirmada no nulo); en otro caso, pendiente.
    /// </summary>
    public class REDABI_SembrandoVidaProductorDTO
    {
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public bool bDeclaradoSi { get; set; }
        public System.DateTime? dFechaDeclaracionSi { get; set; }
        public int? iCveCartaFirmada { get; set; }
        public string? cFileId { get; set; }
        public string? cNombreArchivo { get; set; }
        public System.DateTime? dFechaCarta { get; set; }
    }

    /// <summary>
    /// Firma de la declaración: solo viajan los productores que SÍ están en Sembrando Vida.
    /// Los demás productores activos de la comunidad quedan declarados como "no pertenece".
    /// </summary>
    public class REDABI_DeclararSembrandoVidaDTO
    {
        public List<int> iCveProductoresSembrandoVida { get; set; } = new List<int>();
    }

    /// <summary>
    /// Fila de la lista de cartas de Sembrando Vida por técnico (SP dbo.REDABI_SembrandoVida_Cartas_Lista).
    /// </summary>
    public class REDABI_SembrandoVida_CartaListaDTO
    {
        public int iCveProductor { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreProductor { get; set; }
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
    }

    /// <summary>
    /// Petición para descargar cartas de Sembrando Vida.
    /// </summary>
    public class REDABI_DescargarCartasSembrandoVidaDTO
    {
        public List<int>? iCveProductores { get; set; }
        public string? dFecha { get; set; }
    }

    /// <summary>
    /// Datos completos por productor para rellenar la plantilla de carta Sembrando Vida (SP dbo.REDABI_SembrandoVida_Cartas_Datos).
    /// </summary>
    public class REDABI_SembrandoVida_CartaDatosDTO
    {
        public int iCveProductor { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreProductor { get; set; }
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cLocalidad { get; set; }
        public string? cMunicipio { get; set; }
        public string? cEntidadFederativa { get; set; }
        public string? cLugar { get; set; }
    }

    /// <summary>
    /// Detalle de la carta firmada de Sembrando Vida en el expediente del productor.
    /// </summary>
    public class REDABI_SembrandoVida_CartaFirmadaDetalleDTO
    {
        public int iCveCartaFirmada { get; set; }
        public string? cFileId { get; set; }
        public string? cNombreArchivo { get; set; }
        public System.DateTime? dFechaRegistro { get; set; }
        public string? cUsuarioRegistro { get; set; }
    }

    /// <summary>
    /// Respuesta de consulta de carta Sembrando Vida en expediente: si el productor está en la lista y los datos de la carta activa si existe.
    /// </summary>
    public class REDABI_SembrandoVida_CartaFirmadaRespuestaDTO
    {
        public bool bEnLista { get; set; }
        public REDABI_SembrandoVida_CartaFirmadaDetalleDTO? carta { get; set; }
    }

    /// <summary>
    /// Formato de suspensión activo de un productor (SP dbo.REDABI_SembrandoVida_Suspension_Lista).
    /// iTipoDocumento: 1 cédula, 2 resolución, 3 citatorio, 4 instructivo.
    /// </summary>
    public class REDABI_SembrandoVida_DocumentoSuspensionDTO
    {
        public int iCveDocumentoSuspension { get; set; }
        public int iCveProductor { get; set; }
        public int iTipoDocumento { get; set; }
        public string? cNombreArchivo { get; set; }
        public System.DateTime? dFechaRegistro { get; set; }
        public string? cUsuarioRegistro { get; set; }
    }

    /// <summary>
    /// Datos internos para descargar un formato de suspensión (SP dbo.REDABI_SembrandoVida_Suspension_Obtener).
    /// </summary>
    public class REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO
    {
        public int iCveDocumentoSuspension { get; set; }
        public int iCveProductor { get; set; }
        public int iCveComunidad { get; set; }
        public int iTipoDocumento { get; set; }
        public string? cFileId { get; set; }
        public string? cNombreArchivo { get; set; }
    }
}
