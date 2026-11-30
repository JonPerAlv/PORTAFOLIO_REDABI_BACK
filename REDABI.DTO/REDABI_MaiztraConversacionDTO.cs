namespace REDABI.DTO
{
    /// <summary>
    /// Pregunta libre a La Maíztra. Sin <see cref="cIdConversacion"/> abre una conversación
    /// nueva; el historial lo guarda el back, así que el front nunca lo manda.
    /// </summary>
    public class REDABI_MaiztraConversarDTO
    {
        public string? cIdConversacion { get; set; }
        public string cPregunta { get; set; } = "";
    }

    public class REDABI_MaiztraRespuestaDTO
    {
        public string cIdConversacion { get; set; } = "";

        /// <summary>Texto plano, sin markdown.</summary>
        public string cRespuesta { get; set; } = "";

        /// <summary>Con 0 el back ya no acepta preguntas en esta conversación.</summary>
        public int iPreguntasRestantes { get; set; }

        /// <summary>
        /// Falso si alguna cifra de <see cref="cRespuesta"/> no aparece en lo que regresaron
        /// los SPs durante la conversación. No bloquea la respuesta: el front la marca.
        /// </summary>
        public bool bVerificada { get; set; }

        /// <summary>Corte de la última herramienta que se ejecutó; nulo si no se usó ninguna.</summary>
        public string? cCorte { get; set; }

        /// <summary>
        /// La ficha completa (con los puntos del mapa) cuando el modelo pidió una en esta
        /// pregunta. El modelo la ve sin coordenadas; el front sí las recibe para dibujar.
        /// </summary>
        public REDABI_MaiztraFichaGiraDTO? ficha { get; set; }

        /// <summary>
        /// Saludo en una lengua del lugar consultado, del catálogo del back (nunca del modelo).
        /// Nulo si la pregunta no trajo lenguas o ninguna tiene saludo en el catálogo.
        /// </summary>
        public REDABI_MaiztraSaludoDTO? saludo { get; set; }
    }

    public class REDABI_MaiztraSaludoDTO
    {
        public string cTexto { get; set; } = "";
        public string cSignificado { get; set; } = "";
        public string cLengua { get; set; } = "";
    }

    /// <summary>
    /// Una fila de <c>dbo.REDABI_MaiztraBitacora</c> por pregunta. No cruza la frontera: solo
    /// la escribe el back.
    /// </summary>
    public class REDABI_MaiztraBitacoraDTO
    {
        public string cIdConversacion { get; set; } = "";
        public int iCveUsuario { get; set; }
        public int iPregunta { get; set; }
        public string cPregunta { get; set; } = "";
        public string? cRespuesta { get; set; }

        /// <summary>OK, NEGATIVA, o el código con que cortó (LIMITE_CONVERSACION, NO_DISPONIBLE, ERROR).</summary>
        public string cResultado { get; set; } = "ERROR";
        public bool? bVerificada { get; set; }
        public bool bFicha { get; set; }
        public int iLlamadas { get; set; }
        public int iTokensEntrada { get; set; }
        public int iTokensSalida { get; set; }
        public int iMilisegundos { get; set; }
        public string cModelo { get; set; } = "";

        /// <summary>JSON con cada herramienta pedida: nombre, entrada, error (nulo si salió bien) y ms.</summary>
        public string? cHerramientas { get; set; }
    }
}
