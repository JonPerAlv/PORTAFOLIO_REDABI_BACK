using Redabi.Curp.Modelo;
using Redabi.Curp.Validacion;

namespace Redabi.Curp.Extraccion;

/// <summary>
/// Decide QUE campos de la lectura de vision entran en la lectura local, y cuales no.
///
/// Logica pura: no toca red ni SDK, asi que se prueba entera sin credenciales. Las pruebas
/// usan los valores reales del lote de 12 constancias.
///
/// ------------------------------------------------------------------------------------
/// POR QUE SELECTIVA Y NO A TODO O NADA
/// ------------------------------------------------------------------------------------
///
/// La medicion sobre 12 documentos reales dio 41 campos que solo aporto la vision. Al
/// mirar las notas del propio modelo, 16 de ellos (fecha de nacimiento y sexo) estaban
/// DEDUCIDOS de la CURP, no leidos del papel; en una de las notas el modelo llego a
/// escribir "lo cual no deberia hacer".
///
/// Fusionar esos 16 seria activamente danino, no solo inutil. Las verificaciones 4, 5 y 8
/// contrastan el campo impreso CONTRA la CURP. Si el campo impreso sale de la CURP, la
/// verificacion se compara consigo misma, pasa siempre, y el documento acumula las dos
/// verificaciones cruzadas que exige MinimoVerificacionesCruzadasParaValido sin que nadie
/// haya corroborado nada. Se fabricaria corroboracion de la nada, que es exactamente lo
/// que ese umbral existe para impedir.
///
/// De ahi las tres politicas de abajo. Ninguna es una preferencia estetica: cada una sale
/// de un caso concreto del lote.
/// </summary>
public static class FusionadorVision
{
    /// <summary>Los tres campos del nombre viajan juntos. Ver PoliticaNombre.</summary>
    private const string MotivoHueco = "hueco: la ruta local no leyo el campo";
    private const string MotivoNombre = "nombre completo: el reparto local fallo y la vision si lo separo";
    private const string MotivoCurpAusente = "la ruta local no obtuvo ninguna CURP";
    private const string MotivoCurpImplausible = "la CURP del OCR implica una fecha imposible y la de vision no";

    /// <summary>
    /// Fusiona en <paramref name="destino"/> lo que la ruta 4 puede aportar y devuelve el
    /// detalle de lo admitido. Muta <paramref name="destino"/>.
    /// </summary>
    /// <param name="destino">La lectura local. Se modifica.</param>
    /// <param name="vision">Lo que leyo el agente lector.</param>
    /// <param name="opciones">Umbrales de la ruta 4.</param>
    /// <param name="edadMaxima">Edad maxima admitida, para el filtro de plausibilidad de la CURP.</param>
    /// <param name="hoy">Fecha de referencia. Parametrizada para que las pruebas no caduquen.</param>
    public static IReadOnlyList<CampoFusionado> Fusionar(
        CamposCurp destino,
        LecturaVision? vision,
        VisionOpciones opciones,
        int edadMaxima,
        DateTime? hoy = null)
    {
        if (destino is null) throw new ArgumentNullException(nameof(destino));
        if (opciones is null) throw new ArgumentNullException(nameof(opciones));

        var fusiones = new List<CampoFusionado>();
        if (vision is null || !opciones.Fusionar) return fusiones;

        var fecha = (hoy ?? DateTime.Today).Date;

        // El orden importa: la CURP primero, porque el reparto del nombre de mas abajo y
        // las verificaciones posteriores se apoyan en ella.
        FusionarCurp(destino, vision, opciones, edadMaxima, fecha, fusiones);
        FusionarNombre(destino, vision, opciones, fusiones);

        // Los cinco restantes, solo huecos.
        Rellenar(destino, vision.FechaNacimiento, opciones, fusiones, "FechaNacimiento",
            () => destino.FechaNacimiento, c => destino.FechaNacimiento = c);
        Rellenar(destino, vision.Sexo, opciones, fusiones, "Sexo",
            () => destino.Sexo, c => destino.Sexo = c);
        Rellenar(destino, vision.EntidadNacimiento, opciones, fusiones, "EntidadNacimiento",
            () => destino.EntidadNacimiento, c => destino.EntidadNacimiento = c);
        Rellenar(destino, vision.Folio, opciones, fusiones, "Folio",
            () => destino.Folio, c => destino.Folio = c);
        Rellenar(destino, vision.FechaEmision, opciones, fusiones, "FechaEmision",
            () => destino.FechaEmision, c => destino.FechaEmision = c);

        return fusiones;
    }

    // =====================================================================================
    // Politica 1: los campos normales solo RELLENAN HUECOS
    // =====================================================================================

    /// <summary>
    /// Un campo de vision entra solo si el modelo declaro haberlo leido del papel, si su
    /// confianza llega al minimo, y si la ruta local no leyo nada en ese campo.
    ///
    /// Nunca pisa un valor local, ni siquiera con mas confianza. Cuando las dos rutas leen
    /// cosas distintas nadie sabe cual acierta sin mirar el documento, y para eso esta el
    /// arbitro, que produce un dictamen razonado en vez de un desempate por decimales.
    /// Pisar valores convertiria cada decimal de confianza autodeclarada en un cambio de
    /// dato, y esa confianza la declara el propio modelo que puede estar equivocado.
    /// </summary>
    private static void Rellenar(
        CamposCurp destino,
        CampoVision candidato,
        VisionOpciones opciones,
        List<CampoFusionado> fusiones,
        string nombre,
        Func<CampoExtraido> leer,
        Action<CampoExtraido> escribir)
    {
        if (!Admisible(candidato, opciones)) return;
        if (leer().TieneValor) return;

        var campo = AExtraido(candidato, opciones);
        escribir(campo);
        fusiones.Add(Anotar(nombre, campo, MotivoHueco));
    }

    // =====================================================================================
    // Politica 2: el nombre se fusiona como una unidad, no campo a campo
    // =====================================================================================

    /// <summary>
    /// Nombres, apellido paterno y materno son UN dato repartido en tres casillas, no tres
    /// datos independientes.
    ///
    /// El caso que lo obliga esta en el lote: una constancia imprime el nombre en una sola
    /// linea, el OCR lo lee entero en Nombres ("MARIA DEL CARMEN DE LA CRUZ FRIAS") y
    /// SeparadorNombre se rinde porque ninguna division cuadra con las iniciales. La vision
    /// SI lo separa bien. Si se rellenaran solo los huecos, entrarian los dos apellidos y
    /// se quedaria el Nombres local sin recortar: el resultado tendria los apellidos
    /// duplicados dentro de Nombres y la verificacion 9 se evaluaria sobre un nombre
    /// incoherente. Peor que no fusionar nada.
    ///
    /// Asi que cuando la vision aporta un apellido paterno que falta en local, se sustituye
    /// el trio completo. Es la unica situacion en la que esta clase pisa un valor local, y
    /// se pisa uno que ya se sabe mal repartido.
    /// </summary>
    private static void FusionarNombre(
        CamposCurp destino, LecturaVision vision, VisionOpciones opciones, List<CampoFusionado> fusiones)
    {
        // Si local ya trae los apellidos separados, el documento los traia y no hay nada
        // que arreglar: se cae al relleno de huecos normal.
        if (destino.ApellidoPaterno.TieneValor || !Admisible(vision.ApellidoPaterno, opciones))
        {
            Rellenar(destino, vision.Nombres, opciones, fusiones, "Nombres",
                () => destino.Nombres, c => destino.Nombres = c);
            Rellenar(destino, vision.ApellidoPaterno, opciones, fusiones, "ApellidoPaterno",
                () => destino.ApellidoPaterno, c => destino.ApellidoPaterno = c);
            Rellenar(destino, vision.ApellidoMaterno, opciones, fusiones, "ApellidoMaterno",
                () => destino.ApellidoMaterno, c => destino.ApellidoMaterno = c);
            return;
        }

        // Hay apellido paterno en vision y no en local: se sustituye el trio.
        var motivo = destino.Nombres.TieneValor ? MotivoNombre : MotivoHueco;

        if (Admisible(vision.Nombres, opciones))
        {
            destino.Nombres = AExtraido(vision.Nombres, opciones);
            fusiones.Add(Anotar("Nombres", destino.Nombres, motivo));
        }

        destino.ApellidoPaterno = AExtraido(vision.ApellidoPaterno, opciones);
        fusiones.Add(Anotar("ApellidoPaterno", destino.ApellidoPaterno, motivo));

        if (Admisible(vision.ApellidoMaterno, opciones))
        {
            destino.ApellidoMaterno = AExtraido(vision.ApellidoMaterno, opciones);
            fusiones.Add(Anotar("ApellidoMaterno", destino.ApellidoMaterno, motivo));
        }
    }

    // =====================================================================================
    // Politica 3: la CURP tiene sus propias reglas, y son las mas estrictas
    // =====================================================================================

    /// <summary>
    /// La CURP es el campo con mas consecuencias y el unico donde pisar un valor local
    /// merece el riesgo, en un caso muy concreto.
    ///
    /// Requisito previo e innegociable: la candidata tiene que tener forma valida y
    /// checksum correcto. Eso solo ya descarta el error real que cometio el modelo en el
    /// lote, donde devolvio una CURP de 17 caracteres con confianza 0.95.
    ///
    /// Ademas:
    ///
    ///   - Si local no tiene CURP, se admite. Es el documento del lote que el modulo no
    ///     supo leer por ninguna de las tres rutas.
    ///
    ///   - Nunca se pisa una CURP venida de QR ni de la capa de texto. Esas son datos
    ///     digitales, no una interpretacion de pixeles, y en el lote el modelo se equivoco
    ///     precisamente contra un QR.
    ///
    ///   - A una CURP del OCR se la pisa SOLO si la local es implausible y la de vision no.
    ///     Este es el caso GAOF690314HTCRVR07: el OCR leyo la homoclave como letra O en vez
    ///     de cero. Las dos variantes pasan el checksum (es la colision documentada en
    ///     CurpCorrector.EsPlausible), pero la del OCR implica nacer en 2069. El checksum es
    ///     DEMOSTRABLEMENTE incapaz de dirimir esto; la plausibilidad si. Sin esta regla, el
    ///     unico ErrorClaro del lote se queda como esta.
    ///
    /// No se mira la confianza autodeclarada en ninguno de los tres casos, a proposito: el
    /// checksum y la plausibilidad son hechos comprobables, y una opinion del modelo no
    /// tiene por que participar en una decision que se puede tomar con hechos.
    /// </summary>
    private static void FusionarCurp(
        CamposCurp destino,
        LecturaVision vision,
        VisionOpciones opciones,
        int edadMaxima,
        DateTime hoy,
        List<CampoFusionado> fusiones)
    {
        var candidata = CurpEstructura.Normalizar(vision.Curp.Valor);

        // Se exige plausible, no solo checksum: una CURP con checksum correcto que implica
        // nacer en el futuro no es mejor que la que ya habia.
        if (!CurpCorrector.EsPlausible(candidata, hoy, edadMaxima)) return;

        string motivo;

        if (!destino.Curp.TieneValor)
        {
            motivo = MotivoCurpAusente;
        }
        else if (destino.Curp.Origen == OrigenDato.Ocr &&
                 !CurpCorrector.EsPlausible(
                     CurpEstructura.Normalizar(destino.Curp.Valor), hoy, edadMaxima))
        {
            motivo = MotivoCurpImplausible;
        }
        else
        {
            return;
        }

        var campo = CampoExtraido.De(
            candidata, Techo(vision.Curp.Confianza, opciones), OrigenDato.Vision, vision.Curp.Valor);

        destino.Curp = campo;
        fusiones.Add(Anotar("Curp", campo, motivo));
    }

    // =====================================================================================
    // Auxiliares
    // =====================================================================================

    /// <summary>
    /// Un campo de vision es admisible si el modelo dice haberlo LEIDO del documento y
    /// llega al minimo de confianza.
    ///
    /// El requisito de Impreso es el filtro que da nombre a toda esta clase. Sin el, la
    /// fusion selectiva no se distingue de la fusion a secas.
    /// </summary>
    private static bool Admisible(CampoVision campo, VisionOpciones opciones)
        => campo.TieneValor
           && campo.Impreso
           && campo.Confianza >= opciones.ConfianzaMinimaParaFusionar;

    private static CampoExtraido AExtraido(CampoVision campo, VisionOpciones opciones)
        => CampoExtraido.De(campo.Valor, Techo(campo.Confianza, opciones), OrigenDato.Vision, campo.Nota);

    /// <summary>
    /// La confianza de un campo de vision se acota por debajo de la del QR (1.00) y la de
    /// la capa de texto (0.95).
    ///
    /// La declara el propio modelo, asi que no es comparable con las otras: un 0.97 suyo no
    /// significa lo mismo que un 0.95 de PdfPig, que es una lectura exacta. El techo impide
    /// que una opinion optimista se ordene por delante de un hecho.
    /// </summary>
    private static double Techo(double confianza, VisionOpciones opciones)
        => Math.Clamp(confianza, 0.0, opciones.ConfianzaMaxima);

    private static CampoFusionado Anotar(string nombre, CampoExtraido campo, string motivo)
        => new() { Campo = nombre, Valor = campo.Valor, Confianza = campo.Confianza, Motivo = motivo };
}
