using System.Text.Json.Serialization;

namespace Redabi.Curp.Modelo;

/// <summary>
/// Las verificaciones del reverso del INE. Se devuelven todas, siempre, por separado.
///
/// Es un enum aparte del de CURP y no una ampliacion de aquel a proposito: son dos
/// contratos distintos que el frontend tipa por separado, y meter codigos de INE en
/// CodigoVerificacion obligaria a que la pantalla de CURP supiera de credenciales.
/// </summary>
/// <remarks>
/// Se serializa como CADENA y no como numero. La API no registra JsonStringEnumConverter
/// global, asi que por defecto un enum sale como entero, y el frontend tipa estos valores
/// como uniones de cadenas ('Valido', 'Qr', ...) y los compara con ===. Un 0 nunca va a
/// ser igual a 'Valido'. El convertidor va como atributo del tipo, no en la configuracion
/// global, para no cambiar la forma de ningun otro endpoint del repositorio.
/// </remarks>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CodigoVerificacionIne
{
    /// <summary>Se localizaron 3 lineas de 30 caracteres del alfabeto de la MRZ.</summary>
    EstructuraMrz = 1,

    /// <summary>Digito verificador del numero de documento (el CIC).</summary>
    DigitoDocumento = 2,

    /// <summary>Digito verificador de la fecha de nacimiento.</summary>
    DigitoNacimiento = 3,

    /// <summary>Digito verificador de la fecha de vencimiento.</summary>
    DigitoVencimiento = 4,

    /// <summary>
    /// Digito verificador compuesto. Es el mas importante de los cuatro: cubre los datos
    /// opcionales, y por tanto es el unico que protege el numero de 13 digitos que se
    /// devuelve como identificacion.
    /// </summary>
    DigitoCompuesto = 5,

    /// <summary>
    /// El numero leido de la MRZ contra el leido del QR. Es la unica verificacion que
    /// cruza DOS fuentes independientes en vez de comprobar una consigo misma, asi que es
    /// la que de verdad corrobora. NoEvaluable cuando solo se pudo leer una de las dos.
    /// </summary>
    NumeroCoincideQr = 6,

    /// <summary>La fecha de vencimiento no ha pasado.</summary>
    VigenciaVigente = 7,

    /// <summary>Tipo de documento "ID", estado emisor "MEX" y nacionalidad "MEX".</summary>
    PaisEmisor = 8
}

/// <summary>
/// Una verificacion del reverso del INE. Misma forma que <see cref="Verificacion"/> de
/// CURP; se duplica la clase porque el tipo del codigo es distinto y generalizarla con un
/// parametro de tipo complicaria la serializacion sin ganar nada.
/// </summary>
public sealed class VerificacionIne
{
    public CodigoVerificacionIne Codigo { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ResultadoVerificacion Resultado { get; init; }
    public string? Detalle { get; init; }

    public static VerificacionIne Pasa(CodigoVerificacionIne c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.Pasa, Detalle = d };

    public static VerificacionIne Falla(CodigoVerificacionIne c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.Falla, Detalle = d };

    public static VerificacionIne NoEvaluable(CodigoVerificacionIne c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.NoEvaluable, Detalle = d };
}

/// <summary>
/// Desglose posicional de un bloque de MRZ TD1, tal como se leyo.
///
/// Conserva las tres lineas crudas ademas de los campos ya partidos. No es redundancia:
/// cuando el reparto de apellidos sale mal (compuestos) o un digito no cuadra, lo unico
/// que permite a una persona entender que paso es el original.
/// </summary>
public sealed class MrzTd1Desglose
{
    public string Linea1 { get; init; } = string.Empty;
    public string Linea2 { get; init; } = string.Empty;
    public string Linea3 { get; init; } = string.Empty;

    public string TipoDocumento { get; init; } = string.Empty;
    public string EstadoEmisor { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public char DigitoDocumento { get; init; }
    public string DatosOpcionales1 { get; init; } = string.Empty;

    public string FechaNacimientoCruda { get; init; } = string.Empty;
    public char DigitoNacimiento { get; init; }

    /// <summary>Caracter crudo. El INE usa 'H'/'M' en espanol, no 'M'/'F' de ICAO.</summary>
    public char Sexo { get; init; }

    public string FechaVencimientoCruda { get; init; } = string.Empty;
    public char DigitoVencimiento { get; init; }
    public string Nacionalidad { get; init; } = string.Empty;
    public string DatosOpcionales2 { get; init; } = string.Empty;
    public char DigitoCompuesto { get; init; }

    /// <summary>La cadena de 50 caracteres sobre la que se calcula el digito compuesto.</summary>
    public string CadenaCompuesta { get; init; } = string.Empty;

    public string? ApellidoPaterno { get; init; }
    public string? ApellidoMaterno { get; init; }
    public string? Nombres { get; init; }

    /// <summary>Los 13 digitos que el INE llama OCR, sacados de los datos opcionales.</summary>
    public string? NumeroIdentificacion { get; init; }

    public DateTime? FechaNacimiento { get; init; }
    public DateTime? FechaVencimiento { get; init; }

    public bool DocumentoValido { get; init; }
    public bool NacimientoValido { get; init; }
    public bool VencimientoValido { get; init; }
    public bool CompuestoValido { get; init; }

    /// <summary>true solo si los cuatro digitos verificadores cuadran.</summary>
    public bool TodoValido => DocumentoValido && NacimientoValido && VencimientoValido && CompuestoValido;
}

/// <summary>
/// Un campo extraido del reverso, con su confianza y la ruta de la que salio.
///
/// POR QUE NO SE REUTILIZA <see cref="CampoExtraido"/>, que es identico en forma: porque
/// su propiedad Origen tendria que serializarse como cadena para que el frontend la
/// entienda, y CampoExtraido lo comparte el lector de CURP. Anotarlo alli cambiaria la
/// respuesta de un endpoint que ya esta en produccion, que es un cambio de contrato ajeno
/// a este modulo. Veinte lineas duplicadas salen mas baratas que acoplar los dos
/// contratos, y ademas dejan el del INE libre para evolucionar por su cuenta.
/// </summary>
public sealed class CampoIne
{
    public string? Valor { get; init; }

    /// <summary>0.0 - 1.0.</summary>
    public double Confianza { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OrigenDato Origen { get; init; } = OrigenDato.Ninguno;

    /// <summary>Lo que se leyo antes de normalizar. Util para calibrar el OCR.</summary>
    public string? TextoCrudo { get; init; }

    public static CampoIne Vacio => new() { Valor = null, Confianza = 0.0, Origen = OrigenDato.Ninguno };

    public static CampoIne De(string? valor, double confianza, OrigenDato origen, string? crudo = null)
        => new() { Valor = valor, Confianza = confianza, Origen = origen, TextoCrudo = crudo };

    public bool TieneValor => !string.IsNullOrWhiteSpace(Valor);
}

/// <summary>Los campos que se extraen del reverso de una credencial.</summary>
public sealed class CamposIne
{
    /// <summary>
    /// El numero de 13 digitos que identifica la credencial. Es el dato que se pide.
    /// Tiene dos fuentes independientes: el QR y los datos opcionales de la MRZ.
    /// </summary>
    public CampoIne Numero { get; set; } = CampoIne.Vacio;

    /// <summary>Codigo de identificacion de la credencial, 9 digitos. Sale del mismo par de fuentes.</summary>
    public CampoIne Cic { get; set; } = CampoIne.Vacio;

    public CampoIne Nombres { get; set; } = CampoIne.Vacio;
    public CampoIne ApellidoPaterno { get; set; } = CampoIne.Vacio;
    public CampoIne ApellidoMaterno { get; set; } = CampoIne.Vacio;

    /// <summary>ISO yyyy-MM-dd. Con dia y mes, a diferencia del rango de anos del anverso.</summary>
    public CampoIne FechaVencimiento { get; set; } = CampoIne.Vacio;

    /// <summary>ISO yyyy-MM-dd.</summary>
    public CampoIne FechaNacimiento { get; set; } = CampoIne.Vacio;

    /// <summary>'H' u 'M' tal como lo imprime el INE. Sin traducir a la convencion de ICAO.</summary>
    public CampoIne Sexo { get; set; } = CampoIne.Vacio;

    /// <summary>ISO yyyy-MM-dd. Solo la da el QR; la MRZ no la lleva.</summary>
    public CampoIne FechaEmision { get; set; } = CampoIne.Vacio;

    /// <summary>Folio impreso junto a la firma. Solo lo da el QR.</summary>
    public CampoIne Folio { get; set; } = CampoIne.Vacio;

    /// <summary>
    /// Los 11 primeros caracteres de la CURP que le corresponderian al titular, deducidos
    /// del nombre, la fecha de nacimiento y el sexo de la MRZ. Ejemplo: "MOSR020519H".
    ///
    /// Sirve para LOCALIZAR al productor ya dado de alta y colgarle la credencial. No es un
    /// dato de la credencial ni sustituye a la CURP real: es una clave de busqueda.
    ///
    /// Las cuatro primeras letras dependen de haber repartido bien los dos apellidos, y la
    /// MRZ no siempre permite hacerlo (ver <see cref="Validacion.SeparadorNombre.ClaveInicial"/>).
    /// Las posiciones 5 a 11, fecha y sexo, no dependen del reparto y llegan protegidas por
    /// el digito verificador de la fecha. Una busqueda que no encuentre nada con los 11
    /// caracteres deberia reintentar con esas siete.
    /// </summary>
    public CampoIne ClaveVinculacion { get; set; } = CampoIne.Vacio;

    /// <summary>CURP completa de 18 caracteres extraída del anverso o deducida.</summary>
    public CampoIne Curp { get; set; } = CampoIne.Vacio;

    public IEnumerable<(string Clave, CampoIne Campo)> Todos()
    {
        yield return (nameof(Numero), Numero);
        yield return (nameof(Cic), Cic);
        yield return (nameof(Nombres), Nombres);
        yield return (nameof(ApellidoPaterno), ApellidoPaterno);
        yield return (nameof(ApellidoMaterno), ApellidoMaterno);
        yield return (nameof(FechaVencimiento), FechaVencimiento);
        yield return (nameof(FechaNacimiento), FechaNacimiento);
        yield return (nameof(Sexo), Sexo);
        yield return (nameof(FechaEmision), FechaEmision);
        yield return (nameof(Folio), Folio);
        yield return (nameof(ClaveVinculacion), ClaveVinculacion);
        yield return (nameof(Curp), Curp);
    }
}

/// <summary>Una credencial detectada dentro del documento subido.</summary>
public sealed class CredencialLeida
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public EstadoLectura Estado { get; init; }
    public double ConfianzaGlobal { get; init; }
    public CamposIne Campos { get; init; } = new();
    public IReadOnlyList<VerificacionIne> Verificaciones { get; init; } = Array.Empty<VerificacionIne>();

    /// <summary>El desglose de la MRZ. Null cuando solo se pudo leer el QR.</summary>
    public MrzTd1Desglose? Mrz { get; init; }

    /// <summary>Correccion aplicada a la MRZ, si la hubo. Null cuando no hizo falta.</summary>
    public CorreccionChecksum? Correccion { get; init; }

    /// <summary>Pagina del PDF, 1-indexada, donde se encontro esta credencial.</summary>
    public int Pagina { get; init; }

    public IReadOnlyList<string> Advertencias { get; init; } = Array.Empty<string>();
}

/// <summary>
/// Resultado de analizar un documento.
///
/// Lleva una LISTA de credenciales y no una sola porque el mismo PDF puede traer el frente
/// y el reverso fotografiados juntos, o dos credenciales en la misma hoja. Devolver solo
/// la primera descartaria la segunda en silencio, que es justo el tipo de fallo que nadie
/// detecta hasta que ya hay datos mal capturados.
///
/// La lista vacia es un resultado legitimo, no un error: significa que no se detecto
/// ninguna credencial legible. Quien llame decide como mostrarlo.
/// </summary>
public sealed class IneLecturaResultado
{
    public IReadOnlyList<CredencialLeida> Credenciales { get; init; } = Array.Empty<CredencialLeida>();

    /// <summary>JPEG en base64 de la pagina 1, para el visor del frontend. Null si esta desactivado.</summary>
    public string? ImagenPagina1Base64 { get; init; }

    public TimeSpan Duracion { get; init; }

    /// <summary>Texto completo del OCR. Util para calibrar, ruidoso en produccion.</summary>
    public string? TextoFuente { get; init; }

    public IReadOnlyList<string> Advertencias { get; init; } = Array.Empty<string>();
}
