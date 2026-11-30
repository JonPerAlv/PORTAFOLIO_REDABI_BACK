using System;
using System.Collections.Generic;

namespace REDABI.DTO
{
    public class NotificacionDTO
    {
        public int iCveNotificacion { get; set; }
        public string cModulo { get; set; } = string.Empty;
        public string cTipo { get; set; } = string.Empty;
        public string cTitulo { get; set; } = string.Empty;
        public string? cMensaje { get; set; }
        public int iConteo { get; set; }
        public DateTime dFechaEvento { get; set; }
        public string? cRuta { get; set; }
        public bool bRequiereAccion { get; set; }
        public bool bVista { get; set; }
        public string? cTextoBoton { get; set; }
    }

    public class NotificacionListarRespuestaDTO
    {
        public List<NotificacionDTO> items { get; set; } = new();
        public bool bHayMas { get; set; }
    }

    public class NotificacionContarRespuestaDTO
    {
        public int iNuevas { get; set; }
    }

    public class NotificacionResponderDTO
    {
        public short iRespuesta { get; set; }
    }

    public class AvisoConfirmarLecturaBodyDTO
    {
        public short? iRespuesta { get; set; }
    }
}
