namespace Redabi.Curp.Modelo;

/// <summary>Ruta de la cascada de la que proviene un campo concreto.</summary>
public enum OrigenDato
{
    Ninguno = 0,
    Qr = 1,
    TextoNativo = 2,
    Ocr = 3,
    CorreccionManual = 4,

    /// <summary>
    /// El valor no se leyo del documento: se dedujo de la propia CURP. Hoy solo lo usa el
    /// reparto del nombre completo en constancias que no separan los apellidos.
    ///
    /// Tiene su propio origen y no reutiliza el de la lectura de la que salio porque para
    /// quien revisa no es lo mismo un dato leido que un dato inferido, aunque la inferencia
    /// sea solida. La cadena original se conserva en TextoCrudo.
    /// </summary>
    DeducidoDeCurp = 5,

    /// <summary>
    /// Leido por el modelo de vision (ruta 4) y fusionado en la lectura local.
    ///
    /// Tiene origen propio para que en el resultado se distinga de un vistazo que campos
    /// vienen de un modelo de lenguaje y cuales de las rutas deterministas. Quien audite
    /// un expediente tiene derecho a saber cual es cual sin leer el codigo.
    ///
    /// Solo aparece en campos que el modelo declaro haber leido del documento impreso
    /// (impreso = true). Un valor que el modelo dedujo de la CURP nunca llega a fusionarse
    /// y por tanto nunca lleva este origen. Ver FusionadorVision.
    /// </summary>
    Vision = 6
}

/// <summary>Clasificacion final de la lectura. Tres estados, no dos.</summary>
public enum EstadoLectura
{
    Valido = 0,
    ErrorClaro = 1,
    RequiereRevision = 2
}

/// <summary>
/// Resultado de una verificacion individual. <see cref="NoEvaluable"/> existe porque
/// una comparacion cruzada que no se pudo hacer (el campo impreso no se leyo) no es
/// lo mismo que una que fallo. Mezclarlas impediria recalibrar umbrales despues.
/// </summary>
public enum ResultadoVerificacion
{
    Pasa = 0,
    Falla = 1,
    NoEvaluable = 2
}

/// <summary>Las 8 verificaciones. Se devuelven todas, siempre, por separado.</summary>
public enum CodigoVerificacion
{
    Forma = 1,
    Checksum = 2,
    EntidadExiste = 3,
    FechaCoherente = 4,
    SexoCoherente = 5,
    EntidadCoherente = 6,
    FechaRazonable = 7,
    HomoclaveSiglo = 8,

    /// <summary>
    /// Las iniciales que codifica la CURP contra el nombre impreso. Es la novena y se
    /// anadio despues de medir: hay constancias que no imprimen ni fecha ni sexo, y sin
    /// esta el unico contraste posible en esas era la entidad, que colisiona demasiado.
    /// </summary>
    NombreCoherente = 9
}

/// <summary>Un campo extraido con su confianza y la ruta de la que salio.</summary>
public sealed class CampoExtraido
{
    public string? Valor { get; init; }

    /// <summary>0.0 - 1.0.</summary>
    public double Confianza { get; init; }

    public OrigenDato Origen { get; init; } = OrigenDato.Ninguno;

    /// <summary>Lo que se leyo antes de normalizar. Util para calibrar el OCR.</summary>
    public string? TextoCrudo { get; init; }

    public bool CorregidoManualmente { get; init; }

    public static CampoExtraido Vacio => new() { Valor = null, Confianza = 0.0, Origen = OrigenDato.Ninguno };

    public static CampoExtraido De(string? valor, double confianza, OrigenDato origen, string? crudo = null)
        => new() { Valor = valor, Confianza = confianza, Origen = origen, TextoCrudo = crudo };

    public bool TieneValor => !string.IsNullOrWhiteSpace(Valor);
}

/// <summary>Los 9 campos del formato de constancia de CURP.</summary>
public sealed class CamposCurp
{
    public CampoExtraido Curp { get; set; } = CampoExtraido.Vacio;
    public CampoExtraido Nombres { get; set; } = CampoExtraido.Vacio;
    public CampoExtraido ApellidoPaterno { get; set; } = CampoExtraido.Vacio;
    public CampoExtraido ApellidoMaterno { get; set; } = CampoExtraido.Vacio;

    /// <summary>Normalizada a ISO 8601 (yyyy-MM-dd) cuando se pudo interpretar.</summary>
    public CampoExtraido FechaNacimiento { get; set; } = CampoExtraido.Vacio;

    /// <summary>Normalizado a "H" o "M".</summary>
    public CampoExtraido Sexo { get; set; } = CampoExtraido.Vacio;

    /// <summary>Normalizada a la clave de 2 letras (AS, BC, ... NE).</summary>
    public CampoExtraido EntidadNacimiento { get; set; } = CampoExtraido.Vacio;

    public CampoExtraido Folio { get; set; } = CampoExtraido.Vacio;
    public CampoExtraido FechaEmision { get; set; } = CampoExtraido.Vacio;

    /// <summary>
    /// Copia superficial. Basta porque CampoExtraido es inmutable: nadie muta un campo,
    /// se sustituye entero.
    ///
    /// Existe para una cosa concreta: guardar la lectura local ANTES de fusionar la ruta 4,
    /// para poder compararlas despues. Sin la copia, la comparacion se haria contra unos
    /// campos que ya incluyen lo que aporto la vision, todo saldria "Coincide" y la medida
    /// que justifica la ruta se destruiria a si misma.
    /// </summary>
    public CamposCurp Copia() => new()
    {
        Curp = Curp,
        Nombres = Nombres,
        ApellidoPaterno = ApellidoPaterno,
        ApellidoMaterno = ApellidoMaterno,
        FechaNacimiento = FechaNacimiento,
        Sexo = Sexo,
        EntidadNacimiento = EntidadNacimiento,
        Folio = Folio,
        FechaEmision = FechaEmision,
    };

    public IEnumerable<CampoExtraido> Todos()
    {
        yield return Curp;
        yield return Nombres;
        yield return ApellidoPaterno;
        yield return ApellidoMaterno;
        yield return FechaNacimiento;
        yield return Sexo;
        yield return EntidadNacimiento;
        yield return Folio;
        yield return FechaEmision;
    }
}

public sealed class Verificacion
{
    public CodigoVerificacion Codigo { get; init; }
    public ResultadoVerificacion Resultado { get; init; }
    public string? Detalle { get; init; }

    public static Verificacion Pasa(CodigoVerificacion c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.Pasa, Detalle = d };

    public static Verificacion Falla(CodigoVerificacion c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.Falla, Detalle = d };

    public static Verificacion NoEvaluable(CodigoVerificacion c, string? d = null)
        => new() { Codigo = c, Resultado = ResultadoVerificacion.NoEvaluable, Detalle = d };
}

/// <summary>Resultado del intento de correccion asistida por checksum.</summary>
public sealed class CorreccionChecksum
{
    /// <summary>true solo cuando hubo exactamente un candidato valido y se aplico.</summary>
    public bool CorregidoAutomaticamente { get; init; }

    /// <summary>true cuando varias variantes dan checksum valido. No se elige ninguna.</summary>
    public bool Ambiguo { get; init; }

    public string? Original { get; init; }
    public IReadOnlyList<string> Candidatos { get; init; } = Array.Empty<string>();

    /// <summary>true si se alcanzo el tope de candidatos y la busqueda quedo incompleta.</summary>
    public bool BusquedaTruncada { get; init; }
}

/// <summary>Desglose posicional de una CURP de 18 caracteres.</summary>
public sealed class CurpDesglose
{
    public string Curp { get; init; } = string.Empty;
    public string Iniciales { get; init; } = string.Empty;      // 1-4
    public string FechaAaMmDd { get; init; } = string.Empty;    // 5-10
    public char Sexo { get; init; }                             // 11
    public string Entidad { get; init; } = string.Empty;        // 12-13
    public string Consonantes { get; init; } = string.Empty;    // 14-16
    public char Homoclave { get; init; }                        // 17
    public char DigitoVerificador { get; init; }                // 18

    /// <summary>Fecha reconstruida usando el siglo que implica la homoclave. Null si es imposible.</summary>
    public DateTime? FechaNacimiento { get; init; }

    /// <summary>1900 si la homoclave es digito, 2000 si es letra.</summary>
    public int SigloBase { get; init; }
}

/// <summary>
/// Resultado de buscar una frase concreta en el documento, por ejemplo la marca
/// "CURP Certificada: verificada con el Registro Civil".
///
/// No es una de las 8 verificaciones: aquellas comprueban que el documento es coherente
/// consigo mismo, y esto es un DATO que se lee del documento. Mezclarlos confundiria dos
/// cosas distintas.
///
/// La deteccion es por cobertura de palabras, no por igualdad de cadena: sobre OCR una
/// comparacion exacta falla en cuanto se cuela un caracter.
/// </summary>
public sealed class FraseDetectada
{
    /// <summary>Nombre corto de la frase, para poder referirse a ella desde el frontend.</summary>
    public string Clave { get; init; } = string.Empty;

    /// <summary>Frase buscada, tal como esta configurada.</summary>
    public string Frase { get; init; } = string.Empty;

    public bool Detectada { get; init; }

    /// <summary>Fraccion de las palabras significativas de la frase que se encontraron (0.0 - 1.0).</summary>
    public double Similitud { get; init; }

    /// <summary>Fragmento del documento donde se encontro. Null si no se detecto.</summary>
    public string? TextoEncontrado { get; init; }

    public OrigenDato Origen { get; init; } = OrigenDato.Ninguno;
}

public sealed class CurpLecturaResultado
{
    public EstadoLectura Estado { get; init; }
    public double ConfianzaGlobal { get; init; }
    public CamposCurp Campos { get; init; } = new();
    public IReadOnlyList<Verificacion> Verificaciones { get; init; } = Array.Empty<Verificacion>();
    public CorreccionChecksum? Correccion { get; init; }
    public CurpDesglose? Desglose { get; init; }

    /// <summary>
    /// Frases buscadas en el documento y si se encontraron. Se devuelven TODAS las
    /// configuradas, detectadas o no, para que el frontend pueda mostrar la ausencia
    /// igual que la presencia: que una constancia no diga "CURP Certificada" es
    /// informacion, no falta de informacion.
    /// </summary>
    public IReadOnlyList<FraseDetectada> Frases { get; init; } = Array.Empty<FraseDetectada>();

    /// <summary>JPEG en base64 de la pagina 1, para el visor del frontend. Null si esta desactivado.</summary>
    public string? ImagenPagina1Base64 { get; init; }

    public IReadOnlyList<string> Advertencias { get; init; } = Array.Empty<string>();
    public TimeSpan Duracion { get; init; }

    /// <summary>Texto completo del que se extrajeron los campos. Util para depurar el OCR.</summary>
    public string? TextoFuente { get; init; }

    // --- Ruta 4: lectura de Claude -----------------------------------------------------
    // Las tres propiedades siguientes son ADITIVAS y no participan en Estado ni en
    // ConfianzaGlobal. La ruta de vision corre en paralelo y solo se reporta: quien decide
    // sigue siendo el checksum y las 9 verificaciones. Ver CurpDocumentReader.

    /// <summary>Lo que leyo Claude del mismo documento. Null si la ruta esta apagada o fallo.</summary>
    public LecturaVision? Vision { get; init; }

    /// <summary>
    /// Los 9 campos enfrentados: lectura local contra lectura de Claude. Se devuelven
    /// TODOS, coincidan o no, por el mismo motivo que las frases: que dos rutas
    /// independientes coincidan en un campo es informacion, no ausencia de informacion.
    /// Vacio si no hubo lectura de vision.
    /// </summary>
    public IReadOnlyList<ComparacionCampo> Comparacion { get; init; } = Array.Empty<ComparacionCampo>();

    /// <summary>
    /// Dictamen del segundo agente. Solo se pide cuando hay algo que dirimir, asi que es
    /// null en la mayoria de documentos y eso es lo esperado.
    /// </summary>
    public VeredictoArbitro? Arbitraje { get; init; }

    /// <summary>
    /// Campos que la ruta 4 aporto a Campos, con el motivo de cada uno. Vacio cuando la
    /// fusion esta apagada o cuando no habia nada que aportar.
    ///
    /// Esta lista es la unica forma honesta de leer el resultado: los campos fusionados
    /// llevan OrigenDato.Vision, pero saber POR QUE se admitio cada uno exige esto.
    /// </summary>
    public IReadOnlyList<CampoFusionado> Fusiones { get; init; } = Array.Empty<CampoFusionado>();
}

/// <summary>Tokens facturados por una llamada. Se acumulan para medir el costo real del lote.</summary>
public sealed class UsoTokens
{
    public long Entrada { get; init; }
    public long Salida { get; init; }

    public static UsoTokens Cero => new();

    public UsoTokens Mas(UsoTokens? otro)
        => otro is null ? this : new UsoTokens { Entrada = Entrada + otro.Entrada, Salida = Salida + otro.Salida };
}

/// <summary>
/// Un campo tal como lo leyo el modelo de vision.
///
/// No es un CampoExtraido y no se reutiliza aquel a proposito: CampoExtraido lleva un
/// OrigenDato que dice de que ruta LOCAL salio, y meter una cuarta ruta ahi haria que la
/// lectura de Claude pudiera colarse en Fusionar por descuido. Al ser un tipo distinto,
/// el compilador impide esa mezcla.
///
/// La confianza es la que el propio modelo declara, no una medida externa. Un modelo puede
/// estar seguro y equivocado, asi que este numero sirve para ordenar dudas, no para dar
/// nada por bueno.
/// </summary>
public sealed class CampoVision
{
    public string? Valor { get; init; }

    /// <summary>0.0 - 1.0, autodeclarada por el modelo.</summary>
    public double Confianza { get; init; }

    /// <summary>
    /// El modelo declara haber copiado este valor de texto impreso en el documento, en
    /// vez de haberlo deducido de la CURP o de otro campo.
    ///
    /// Es el campo que hace posible la fusion selectiva, y no es un detalle: medido sobre
    /// 12 constancias reales, el modelo dedujo de la CURP 16 de los 17 valores que dio
    /// para fecha de nacimiento y sexo. Fusionar esos 16 volveria circulares las
    /// verificaciones 4, 5 y 8 (compararian la CURP contra datos sacados de la CURP),
    /// siempre pasarian, y darian por corroborados documentos que nadie corroboro.
    ///
    /// Por defecto false: si el modelo no lo dice, se asume deducido y no se fusiona. Un
    /// campo que se pierde por prudencia cuesta una revision manual; uno que se cuela por
    /// confianza cuesta un dato malo dado por bueno.
    /// </summary>
    public bool Impreso { get; init; }

    /// <summary>Por que duda, cuando duda. Null si no dijo nada.</summary>
    public string? Nota { get; init; }

    public bool TieneValor => !string.IsNullOrWhiteSpace(Valor);

    public static CampoVision Vacio => new();
}

/// <summary>Lectura completa del agente 1 (lector) sobre un documento.</summary>
public sealed class LecturaVision
{
    public string Modelo { get; init; } = string.Empty;

    public CampoVision Curp { get; init; } = CampoVision.Vacio;
    public CampoVision Nombres { get; init; } = CampoVision.Vacio;
    public CampoVision ApellidoPaterno { get; init; } = CampoVision.Vacio;
    public CampoVision ApellidoMaterno { get; init; } = CampoVision.Vacio;

    /// <summary>ISO 8601 (yyyy-MM-dd), igual que el campo local, para poder compararlos.</summary>
    public CampoVision FechaNacimiento { get; init; } = CampoVision.Vacio;

    /// <summary>"H" o "M".</summary>
    public CampoVision Sexo { get; init; } = CampoVision.Vacio;

    /// <summary>Clave de 2 letras (AS, BC, ... NE).</summary>
    public CampoVision EntidadNacimiento { get; init; } = CampoVision.Vacio;

    public CampoVision Folio { get; init; } = CampoVision.Vacio;
    public CampoVision FechaEmision { get; init; } = CampoVision.Vacio;

    /// <summary>Lo que el modelo quiera anadir sobre el documento en conjunto.</summary>
    public string? Observaciones { get; init; }

    public UsoTokens? Uso { get; init; }
    public TimeSpan Duracion { get; init; }
}

/// <summary>
/// Un campo que la ruta 4 aporto a la lectura local, con el motivo por el que se admitio.
///
/// Se devuelve en el resultado para que la fusion sea AUDITABLE: sin esta lista, saber por
/// que un documento paso de RequiereRevision a Valido obligaria a reproducir la logica
/// mentalmente. Con ella, el propio resultado lo dice.
/// </summary>
public sealed class CampoFusionado
{
    public string Campo { get; init; } = string.Empty;
    public string? Valor { get; init; }
    public double Confianza { get; init; }

    /// <summary>Por que se admitio este campo. Texto corto y estable, pensado para leerse en un informe.</summary>
    public string Motivo { get; init; } = string.Empty;
}

/// <summary>Como quedo un campo al enfrentar la lectura local con la de Claude.</summary>
public enum TipoComparacion
{
    /// <summary>Ninguna de las dos rutas leyo el campo.</summary>
    Ninguno = 0,

    /// <summary>Las dos lo leyeron y dicen lo mismo. Es corroboracion independiente.</summary>
    Coincide = 1,

    /// <summary>Las dos lo leyeron y dicen cosas distintas. Esto dispara al arbitro.</summary>
    Difiere = 2,

    /// <summary>Solo lo leyo la ruta local. Claude no aporto nada aqui.</summary>
    SoloLocal = 3,

    /// <summary>Solo lo leyo Claude. Este es el caso que justifica la ruta 4.</summary>
    SoloVision = 4
}

/// <summary>Un campo enfrentado entre las dos lecturas.</summary>
public sealed class ComparacionCampo
{
    /// <summary>Nombre del campo, igual que la propiedad de CamposCurp.</summary>
    public string Campo { get; init; } = string.Empty;

    public TipoComparacion Tipo { get; init; }

    public string? Local { get; init; }
    public string? Vision { get; init; }

    /// <summary>Ruta local de la que salio el valor local. Un Difiere contra un Qr pesa mas que contra un Ocr.</summary>
    public OrigenDato OrigenLocal { get; init; }

    public double ConfianzaLocal { get; init; }
    public double ConfianzaVision { get; init; }
}

/// <summary>Lo que el arbitro dictamina sobre un campo concreto.</summary>
public sealed class DictamenCampo
{
    public string Campo { get; init; } = string.Empty;

    /// <summary>El valor que el arbitro considera correcto. Null si no se puede decidir.</summary>
    public string? ValorCorrecto { get; init; }

    /// <summary>"local", "vision" o "ninguna".</summary>
    public string Fuente { get; init; } = "ninguna";

    public string? Razon { get; init; }
}

/// <summary>
/// Dictamen del agente 2 (arbitro). Solo se pide cuando hay discrepancias o el estado
/// local no es Valido.
///
/// No cambia el estado del resultado. Su valor es convertir un "RequiereRevision, mirelo
/// usted" en una explicacion de que hay que mirar y por que, que es lo que ahorra tiempo
/// al revisor humano.
/// </summary>
public sealed class VeredictoArbitro
{
    public string Modelo { get; init; } = string.Empty;

    /// <summary>Resumen en una o dos frases.</summary>
    public string? Conclusion { get; init; }

    public IReadOnlyList<DictamenCampo> Campos { get; init; } = Array.Empty<DictamenCampo>();

    /// <summary>true si el arbitro cree que un humano tiene que ver el documento.</summary>
    public bool SugiereRevisionManual { get; init; }

    public UsoTokens? Uso { get; init; }
    public TimeSpan Duracion { get; init; }
}
