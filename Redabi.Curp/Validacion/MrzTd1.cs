using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Zona de lectura mecanica (MRZ) en formato TD1 de ICAO 9303, que es el que imprime el
/// INE en el reverso de la credencial para votar.
///
/// Fuente del algoritmo: ICAO Doc 9303 Parte 3 (digito verificador) y Parte 5 (formato TD1).
///
/// TD1 son 3 lineas de EXACTAMENTE 30 caracteres del alfabeto A-Z, 0-9 y '&lt;' como relleno:
///
///     Linea 1: [1-2]   tipo de documento       "ID"
///              [3-5]   estado emisor           "MEX"
///              [6-14]  numero de documento     el CIC de 9 digitos
///              [15]    digito verificador de 6-14
///              [16-30] datos opcionales        "&lt;&lt;" + el OCR de 13 digitos
///
///     Linea 2: [1-6]   fecha de nacimiento AAMMDD
///              [7]     digito verificador de 1-6
///              [8]     sexo
///              [9-14]  fecha de vencimiento AAMMDD
///              [15]    digito verificador de 9-14
///              [16-18] nacionalidad            "MEX"
///              [19-29] datos opcionales
///              [30]    digito verificador COMPUESTO
///
///     Linea 3: apellidos y nombres, "PATERNO&lt;MATERNO&lt;&lt;NOMBRES"
///
/// Por que importa que sea TD1 y no un formato propietario: los cuatro digitos
/// verificadores convierten el parseo en algo AUTOCOMPROBABLE. Un OCR que se equivoque en
/// un caracter rompe al menos uno de los cuatro, asi que no hace falta confiar en la
/// confianza que reporte Tesseract: el documento se valida a si mismo.
///
/// Verificado contra una credencial real el 2026-09-07: los cuatro digitos cuadran.
///
/// DOS DESVIACIONES DEL ESTANDAR QUE EL INE INTRODUCE, y que este codigo respeta:
///
/// 1. SEXO. ICAO especifica 'M', 'F' o '&lt;'. El INE imprime 'H' (hombre) y 'M' (mujer), en
///    espanol. Una 'M' del INE NO significa "male". Por eso aqui no se valida el sexo
///    contra el conjunto de ICAO ni se traduce: se devuelve el caracter crudo y que lo
///    interprete quien sepa que esta leyendo una credencial mexicana.
///
/// 2. APELLIDOS. ICAO separa identificador primario y secundario con "&lt;&lt;", sin decir nada
///    de como se parte el primario. El INE mete los dos apellidos en el primario separados
///    por un solo '&lt;'. Funciona con apellidos de una palabra y se rompe con los compuestos.
///    Ver <see cref="PartirNombre"/>.
/// </summary>
public static class MrzTd1
{
    /// <summary>Caracteres por linea. En TD1 es fijo: ni 29 ni 31 son una MRZ.</summary>
    public const int LongitudLinea = 30;

    /// <summary>Lineas del bloque. TD1 son 3 (TD3, el de pasaporte, son 2 de 44).</summary>
    public const int LineasPorBloque = 3;

    /// <summary>Pesos ciclicos del digito verificador de ICAO 9303.</summary>
    private static readonly int[] Pesos = { 7, 3, 1 };

    /// <summary>
    /// Valor numerico de un caracter para el digito verificador: '&lt;' vale 0, los digitos
    /// su propio valor, y las letras 10 ('A') a 35 ('Z').
    /// </summary>
    /// <returns>El valor, o -1 si el caracter no pertenece al alfabeto de la MRZ.</returns>
    public static int ValorDe(char c)
    {
        if (c == '<') return 0;
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'A' && c <= 'Z') return c - 'A' + 10;
        return -1;
    }

    /// <summary>true si el caracter pertenece al alfabeto de la MRZ (A-Z, 0-9, '&lt;').</summary>
    public static bool EsCaracterMrz(char c) => ValorDe(c) >= 0;

    /// <summary>
    /// Digito verificador de un campo, con los pesos 7-3-1 ciclicos.
    /// </summary>
    /// <returns>El digito '0'-'9'.</returns>
    /// <exception cref="ArgumentException">
    /// Hay un caracter fuera del alfabeto de la MRZ. No se silencia mapeandolo a 0: un
    /// caracter desconocido es un error de lectura, no un cero, y tratarlo como cero
    /// produce checksums "validos" por accidente. Mismo criterio que CurpDigitoVerificador.
    /// </exception>
    public static char DigitoVerificador(string campo)
    {
        if (campo is null) throw new ArgumentNullException(nameof(campo));

        var suma = 0;
        for (var i = 0; i < campo.Length; i++)
        {
            var valor = ValorDe(campo[i]);
            if (valor < 0)
                throw new ArgumentException(
                    $"Caracter no valido '{campo[i]}' (U+{(int)campo[i]:X4}) en la posicion {i + 1}.", nameof(campo));

            suma += valor * Pesos[i % 3];
        }

        return (char)('0' + (suma % 10));
    }

    /// <summary>
    /// true si <paramref name="digito"/> es el verificador correcto de <paramref name="campo"/>.
    /// Devuelve false, sin lanzar, cuando el campo trae basura: en la ruta de OCR eso pasa
    /// constantemente y no es excepcional.
    /// </summary>
    public static bool DigitoCorrecto(string? campo, char digito)
    {
        if (string.IsNullOrEmpty(campo)) return false;

        try
        {
            return DigitoVerificador(campo!) == digito;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>
    /// Localiza TODOS los bloques de MRZ dentro de un texto suelto, tipicamente la salida
    /// del OCR de una pagina entera.
    ///
    /// Busca por patron, sin depender de ninguna etiqueta ni de donde caiga la credencial
    /// dentro de la hoja: tres lineas consecutivas de exactamente 30 caracteres del
    /// alfabeto de la MRZ. Mismo enfoque que CurpEstructura.Buscar.
    ///
    /// Devuelve una lista porque una sola imagen puede traer mas de una credencial: es el
    /// caso de quien fotografia el frente y el reverso juntos, o dos credenciales en la
    /// misma hoja. Quedarse con la primera descartaria la segunda en silencio.
    ///
    /// Las lineas en blanco entre medias se ignoran; el OCR mete separaciones espurias con
    /// frecuencia. Lo que NO se ignora es una linea con contenido que no sea MRZ: eso
    /// rompe la racha, porque tres lineas de 30 caracteres separadas por parrafos de texto
    /// casi seguro no son la misma MRZ.
    /// </summary>
    public static IReadOnlyList<string[]> Buscar(string? texto)
    {
        var bloques = new List<string[]>();
        if (string.IsNullOrWhiteSpace(texto)) return bloques;

        // El OCR mete espacios entre los caracteres de la MRZ con mucha frecuencia, porque
        // la fuente OCR-B es monoespaciada y va muy separada. Quitarlos es obligatorio: sin
        // esto casi ninguna linea llega a medir 30.
        var lineas = texto!.Split('\n')
            .Select(l => RecortarBordes(new string(l.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant()))
            .ToList();

        // Se ancla en el PAR de lineas 1 y 2, no en las tres.
        //
        // Es la diferencia entre leer un documento y no leerlo, y la razon es estructural:
        // las lineas 1 y 2 son las unicas con digitos verificadores, asi que exigirles los
        // 30 caracteres exactos es gratis (si sobra o falta algo, el checksum lo dira). La
        // linea 3 son los nombres y NO tiene digito verificador ninguno, asi que su
        // longitud no se puede comprobar contra nada: exigirle 30 exactos no aporta
        // correccion, solo tira bloques enteros.
        //
        // Medido sobre un lote real de identificaciones de campo: habia documentos con las
        // lineas 1 y 2 impecables cuya linea 3 llegaba con un caracter de mas, y se perdian
        // enteros, incluido el numero de identificacion y la fecha de vencimiento, que
        // estaban perfectamente leidos.
        for (var i = 0; i + 1 < lineas.Count; i++)
        {
            if (lineas[i].Length != LongitudLinea || lineas[i + 1].Length != LongitudLinea) continue;
            if (!PareceCredencialMexicana(lineas[i], lineas[i + 1])) continue;

            // La linea 3 se toma si existe y se parece; si no, se deja vacia y el bloque
            // sale sin nombre. Un documento del que se sacan numero, fechas y sexo vale
            // mucho mas que ninguno.
            var tercera = i + 2 < lineas.Count ? NormalizarLineaNombres(lineas[i + 2]) : Relleno();

            bloques.Add(new[] { lineas[i], lineas[i + 1], tercera });
            i += 2;
        }

        return bloques;
    }

    /// <summary>
    /// Filtro barato para no confundir dos lineas cualesquiera de 30 caracteres con una MRZ.
    ///
    /// Hace falta desde que el bloque se ancla en el par de lineas 1 y 2 en vez de en las
    /// tres: aflojar el criterio recupera muchos documentos, pero tambien deja pasar
    /// cualquier par de renglones del anverso que por casualidad midan 30. Medido sobre un
    /// lote real, esos falsos bloques luego fallan los digitos verificadores y salen como
    /// ErrorClaro, asi que nunca enganan; pero ensucian el resultado y hacen perder tiempo a
    /// quien revisa.
    ///
    /// Se comprueba que aparezca "MEX" donde tiene que aparecer: el estado emisor en la
    /// linea 1 (posiciones 3-5) o la nacionalidad en la linea 2 (posiciones 16-18). Basta
    /// con UNO de los dos, para tolerar que el OCR estropee uno. La comparacion normaliza
    /// digitos a letras porque ninguno de los dos campos esta cubierto por digito
    /// verificador y "M3X" es una lectura habitual de "MEX".
    /// </summary>
    private static bool PareceCredencialMexicana(string linea1, string linea2)
        => MrzCorrector.NormalizarAlfabetico(linea1.Substring(2, 3)).Equals("MEX", StringComparison.Ordinal)
           || MrzCorrector.NormalizarAlfabetico(linea2.Substring(15, 3)).Equals("MEX", StringComparison.Ordinal);

    /// <summary>
    /// Ajusta la linea de nombres a 30 caracteres exactos.
    ///
    /// Se recorta por la DERECHA y se rellena por la derecha con '&lt;', que es como termina
    /// siempre esa linea: con relleno. Asi, en el caso normal de que al OCR le sobre o le
    /// falte un caracter en la cola de relleno, no se toca ni una letra del nombre.
    ///
    /// Si el caracter de mas estuviera al principio, el nombre saldria corrido. No hay forma
    /// de detectarlo, porque esta linea no tiene digito verificador. Por eso el desglose
    /// conserva SIEMPRE la linea cruda: quien revise ve lo que se leyo de verdad.
    /// </summary>
    private static string NormalizarLineaNombres(string linea)
    {
        if (linea.Length == 0) return Relleno();
        if (linea.Length == LongitudLinea) return linea;

        // Muy lejos de 30 no es la linea de nombres, es otra cosa.
        if (linea.Length < LongitudLinea - 6 || linea.Length > LongitudLinea + 6) return Relleno();

        return linea.Length > LongitudLinea
            ? linea.Substring(0, LongitudLinea)
            : linea.PadRight(LongitudLinea, '<');
    }

    private static string Relleno() => new('<', LongitudLinea);

    /// <summary>
    /// Quita de los extremos los caracteres que no pertenecen al alfabeto de la MRZ.
    ///
    /// El OCR le pega basura a los bordes de la linea con mucha frecuencia: el borde de la
    /// tarjeta, una mota del escaner o el troquelado salen como un guion o un signo de
    /// puntuacion pegado al principio o al final. Medido sobre un lote real, una linea
    /// perfecta de 30 caracteres llegaba como "-1DMEX2824925828&lt;&lt;0574005636578" (31), y
    /// exigir 30 exactos tiraba el bloque ENTERO, incluidas las otras dos lineas que si
    /// estaban impecables.
    ///
    /// Solo se recortan los extremos, nunca el interior: un caracter ajeno en medio de la
    /// linea si es senal de que esa linea no es una MRZ, o de que se leyo tan mal que no
    /// conviene fiarse. Y no se recorta nada del alfabeto valido, asi que una linea de 32
    /// caracteres legitimos sigue sin colar.
    /// </summary>
    internal static string RecortarBordes(string linea)
    {
        var inicio = 0;
        var fin = linea.Length;

        while (inicio < fin && !EsCaracterMrz(linea[inicio])) inicio++;
        while (fin > inicio && !EsCaracterMrz(linea[fin - 1])) fin--;

        var recortada = linea.Substring(inicio, fin - inicio);

        return recortada.All(EsCaracterMrz) ? recortada : string.Empty;
    }

    /// <summary>
    /// Interpreta un bloque de 3 lineas ya localizado. No corrige nada: reporta lo que hay,
    /// incluidos los digitos verificadores que no cuadran, para que quien llame decida si
    /// intenta corregir o si manda el documento a revision manual.
    /// </summary>
    /// <returns>El desglose, o null si el bloque no tiene la forma de un TD1.</returns>
    public static MrzTd1Desglose? Parsear(IReadOnlyList<string>? lineas, DateTime? hoy = null)
    {
        if (lineas is null || lineas.Count != LineasPorBloque) return null;
        if (lineas.Any(l => l is null || l.Length != LongitudLinea || !l.All(EsCaracterMrz))) return null;

        var l1 = lineas[0];
        var l2 = lineas[1];
        var l3 = lineas[2];

        var numeroDocumento = l1.Substring(5, 9);
        var dvDocumento = l1[14];
        var opcional1 = l1.Substring(15, 15);

        var fechaNacimiento = l2.Substring(0, 6);
        var dvNacimiento = l2[6];
        var sexo = l2[7];
        var fechaVencimiento = l2.Substring(8, 6);
        var dvVencimiento = l2[14];
        var nacionalidad = l2.Substring(15, 3);
        var opcional2 = l2.Substring(18, 11);
        var dvCompuesto = l2[29];

        // El compuesto cubre linea 1 posiciones 6-30 y linea 2 posiciones 1-7, 9-15 y
        // 19-29. Es el unico digito que protege los datos opcionales, y por tanto el unico
        // que protege el numero de 13 digitos del INE, que va ahi y no tiene digito propio.
        var cadenaCompuesta = l1.Substring(5, 25) + l2.Substring(0, 7) + l2.Substring(8, 7) + l2.Substring(18, 11);

        var (paterno, materno, nombres) = PartirNombre(l3);

        return new MrzTd1Desglose
        {
            Linea1 = l1,
            Linea2 = l2,
            Linea3 = l3,

            TipoDocumento = l1.Substring(0, 2),
            EstadoEmisor = l1.Substring(2, 3),
            NumeroDocumento = numeroDocumento,
            DigitoDocumento = dvDocumento,
            DatosOpcionales1 = opcional1,

            FechaNacimientoCruda = fechaNacimiento,
            DigitoNacimiento = dvNacimiento,
            Sexo = sexo,
            FechaVencimientoCruda = fechaVencimiento,
            DigitoVencimiento = dvVencimiento,
            Nacionalidad = nacionalidad,
            DatosOpcionales2 = opcional2,
            DigitoCompuesto = dvCompuesto,
            CadenaCompuesta = cadenaCompuesta,

            ApellidoPaterno = paterno,
            ApellidoMaterno = materno,
            Nombres = nombres,

            DocumentoValido = DigitoCorrecto(numeroDocumento, dvDocumento),
            NacimientoValido = DigitoCorrecto(fechaNacimiento, dvNacimiento),
            VencimientoValido = DigitoCorrecto(fechaVencimiento, dvVencimiento),
            CompuestoValido = DigitoCorrecto(cadenaCompuesta, dvCompuesto),

            NumeroIdentificacion = ExtraerNumeroIdentificacion(opcional1),
            FechaNacimiento = AFecha(fechaNacimiento, esVencimiento: false, hoy),
            FechaVencimiento = AFecha(fechaVencimiento, esVencimiento: true, hoy),
        };
    }

    /// <summary>
    /// El numero de identificacion que se imprime en la credencial (13 digitos, el que el
    /// INE llama OCR) sale de los datos opcionales de la linea 1, detras del relleno.
    ///
    /// No se busca en una posicion fija dentro del campo: se toma la primera racha de 13
    /// digitos seguidos. En la credencial medida el campo es "&lt;&lt;" + 13 digitos, pero el
    /// relleno es justamente la parte del formato con menos garantias, y anclarse a que
    /// sean exactamente dos '&lt;' seria fragil sin ganar nada a cambio.
    /// </summary>
    /// <returns>Los 13 digitos, o null si no hay una racha asi.</returns>
    public static string? ExtraerNumeroIdentificacion(string? datosOpcionales1)
    {
        if (string.IsNullOrEmpty(datosOpcionales1)) return null;

        var racha = 0;
        for (var i = 0; i < datosOpcionales1!.Length; i++)
        {
            if (char.IsDigit(datosOpcionales1[i]))
            {
                racha++;
                if (racha == 13) return datosOpcionales1.Substring(i - 12, 13);
            }
            else
            {
                racha = 0;
            }
        }

        return null;
    }

    /// <summary>
    /// Convierte AAMMDD en fecha. El siglo no viaja en la MRZ, asi que hay que deducirlo, y
    /// la regla no puede ser la misma para las dos fechas:
    ///
    ///   - VENCIMIENTO: siempre 20xx. Una credencial que venciera en 19xx no la va a estar
    ///     capturando nadie, y las vigencias del INE llegan hasta los anos 30.
    ///   - NACIMIENTO: 20xx si esa fecha ya paso, 19xx si no. Sin esta regla, quien nacio
    ///     en 1975 saldria naciendo en 2075.
    ///
    /// El dia y el mes SI se validan: "341331" (mes 13) devuelve null en vez de una fecha
    /// inventada. Un mes imposible es sintoma de OCR mal leido, no un dato a redondear.
    /// </summary>
    /// <returns>La fecha, o null si no son 6 digitos o el dia/mes no existen.</returns>
    public static DateTime? AFecha(string? aammdd, bool esVencimiento, DateTime? hoy = null)
    {
        if (string.IsNullOrEmpty(aammdd) || aammdd!.Length != 6) return null;
        if (!aammdd.All(char.IsDigit)) return null;

        var aa = int.Parse(aammdd.Substring(0, 2));
        var mm = int.Parse(aammdd.Substring(2, 2));
        var dd = int.Parse(aammdd.Substring(4, 2));

        if (mm < 1 || mm > 12) return null;
        if (dd < 1) return null;

        var referencia = (hoy ?? DateTime.Today).Date;
        var anio = 2000 + aa;

        // Se comprueba primero contra el siglo tentativo para poder construir la fecha y
        // decidir el siglo; despues se vuelve a comprobar, porque el 29 de febrero es
        // valido en 2000 y no en 1900.
        if (dd > DateTime.DaysInMonth(anio, mm)) return null;

        if (!esVencimiento && new DateTime(anio, mm, dd) > referencia) anio = 1900 + aa;

        if (dd > DateTime.DaysInMonth(anio, mm)) return null;

        return new DateTime(anio, mm, dd);
    }

    /// <summary>
    /// Reparte la linea 3 en apellido paterno, materno y nombres.
    ///
    /// El formato del INE es "PATERNO&lt;MATERNO&lt;&lt;NOMBRES", con los nombres de pila separados
    /// entre si por '&lt;' tambien. El "&lt;&lt;" parte primario de secundario (eso si es ICAO); el
    /// '&lt;' simple dentro del primario es convencion del INE.
    ///
    /// LIMITE CONOCIDO Y NO RESUELTO: con apellidos compuestos el reparto sale mal.
    /// "DE&lt;LA&lt;CRUZ&lt;&lt;JUAN" da paterno "DE" y materno "LA CRUZ". No hay forma de dirimirlo
    /// desde la propia MRZ, porque el formato no marca donde acaba un apellido y empieza el
    /// otro. Por eso el desglose conserva siempre la linea 3 cruda: quien revise ve el
    /// original y puede corregir el reparto, que es mejor que inventar una heuristica que
    /// acierte a veces y falle en silencio el resto.
    ///
    /// Ademas la MRZ aplana la enye y los acentos: dice "MONTANO" donde el anverso imprime
    /// "MONTA&#209;O". Es correcto segun ICAO y aqui NO se intenta deshacer.
    /// </summary>
    public static (string? Paterno, string? Materno, string? Nombres) PartirNombre(string? linea3)
    {
        if (string.IsNullOrWhiteSpace(linea3)) return (null, null, null);

        var separador = linea3!.IndexOf("<<", StringComparison.Ordinal);

        var primario = separador >= 0 ? linea3.Substring(0, separador) : linea3;
        var secundario = separador >= 0 ? linea3.Substring(separador + 2) : string.Empty;

        var apellidos = Trocear(primario);
        var nombres = Trocear(secundario);

        var paterno = apellidos.Length > 0 ? apellidos[0] : null;
        var materno = apellidos.Length > 1 ? string.Join(' ', apellidos.Skip(1)) : null;

        return (paterno, materno, nombres.Length > 0 ? string.Join(' ', nombres) : null);
    }

    private static string[] Trocear(string campo)
        => campo.Split('<', StringSplitOptions.RemoveEmptyEntries);
}
