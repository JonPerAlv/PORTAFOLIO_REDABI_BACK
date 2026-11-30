using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Correccion de lecturas de MRZ asistida por los digitos verificadores.
///
/// Es el equivalente de <see cref="CurpCorrector"/> para el reverso del INE, pero el
/// problema resulta ser mucho mas facil, y por eso este codigo es mucho mas corto.
///
/// POR QUE NO HAY BUSQUEDA DE VARIANTES. El corrector de CURP tiene que enumerar
/// combinaciones porque en una CURP conviven letras y digitos y una sustitucion puede
/// producir otra clave igual de valida. Aqui no: los tres campos que se corrigen son
/// NUMERICOS en la credencial mexicana (el CIC son 9 digitos, las fechas AAMMDD), asi que
/// toda letra que aparezca en ellos es, por construccion, un error de OCR. No hay nada que
/// elegir: la unica candidata con sentido es la que sustituye TODAS las letras a la vez.
/// Enumerar subconjuntos solo produciria variantes que siguen teniendo una letra en un
/// campo numerico, es decir, variantes que siguen estando mal.
///
/// QUE NO PUEDE ARREGLAR. Un digito leido como OTRO digito ('3' por '8'). El digito
/// verificador lo detecta, pero no dice donde esta el fallo, y probar sustituciones de
/// digito por digito seria inventarse el numero de una credencial hasta que el checksum
/// cuadre. Ese caso se reporta como "sin correccion posible" y va a revision manual, que
/// es la respuesta honesta.
///
/// POR QUE SE CORRIGE CAMPO A CAMPO. Cada campo tiene su propio digito verificador, asi
/// que cada correccion se comprueba contra su propia ancla. El digito compuesto queda
/// libre para hacer de comprobacion final de que las piezas encajan entre si.
/// </summary>
public static class MrzCorrector
{
    /// <summary>
    /// Letras que el OCR produce donde deberia haber un digito, con el digito al que
    /// corresponden. Va en un solo sentido: estos campos no admiten letras, asi que nunca
    /// hay que convertir un digito en letra.
    ///
    /// El conjunto sale de las confusiones tipicas de la fuente OCR-B a baja resolucion.
    /// 'D' y 'Q' por '0', y 'A' por '4', son especificas de esta fuente y no aparecen en el
    /// corrector de CURP, que trabaja sobre texto impreso normal.
    /// </summary>
    private static readonly IReadOnlyDictionary<char, char> LetraADigito =
        new Dictionary<char, char>
        {
            ['O'] = '0',
            ['D'] = '0',
            ['Q'] = '0',
            ['I'] = '1',
            ['L'] = '1',
            ['Z'] = '2',
            ['A'] = '4',
            ['S'] = '5',
            ['G'] = '6',
            ['T'] = '7',
            ['B'] = '8',
        };

    /// <summary>El mismo conjunto de confusiones, en sentido contrario, para campos alfabeticos.</summary>
    private static readonly IReadOnlyDictionary<char, char> DigitoALetra =
        new Dictionary<char, char>
        {
            ['0'] = 'O',
            ['1'] = 'I',
            ['2'] = 'Z',
            ['4'] = 'A',
            ['5'] = 'S',
            ['6'] = 'G',
            ['7'] = 'T',
            ['8'] = 'B',
        };

    /// <summary>
    /// Sustituye por letras los digitos de un campo que es alfabetico por definicion.
    ///
    /// POR QUE HACE FALTA, y es importante: en TD1 las posiciones 1 a 5 de la linea 1 (el
    /// tipo de documento y el estado emisor) NO estan cubiertas por ningun digito
    /// verificador. El compuesto empieza en la posicion 6. Lo mismo pasa con la
    /// nacionalidad, que cae fuera de los tramos que entran en el compuesto.
    ///
    /// Es decir: son los unicos campos de la MRZ donde un fallo de OCR es estructuralmente
    /// indetectable por checksum. Medido sobre un escaneo real, Tesseract leyo "1DMEX"
    /// donde ponia "IDMEX", con los cuatro digitos verificadores cuadrando y el numero
    /// coincidiendo con el del QR. Comparar en crudo convertia esa lectura impecable en un
    /// documento rechazado.
    ///
    /// Solo se usa para COMPARAR, nunca para rellenar un campo que se devuelva: lo que sale
    /// en el desglose es siempre lo que se leyo.
    /// </summary>
    public static string NormalizarAlfabetico(string? campo)
    {
        if (string.IsNullOrEmpty(campo)) return string.Empty;

        var destino = new char[campo!.Length];
        for (var i = 0; i < campo.Length; i++)
        {
            destino[i] = DigitoALetra.TryGetValue(campo[i], out var letra) ? letra : campo[i];
        }

        return new string(destino);
    }

    /// <summary>
    /// Corrige un campo numerico contra su digito verificador sustituyendo todas sus letras
    /// por el digito que les corresponde.
    /// </summary>
    /// <param name="campo">Lectura cruda del campo, ya en mayusculas.</param>
    /// <param name="digito">Digito verificador leido, que actua de ancla.</param>
    /// <param name="opciones">Solo se usa <see cref="CorreccionOpciones.Habilitada"/>.</param>
    /// <returns>
    /// El resultado del intento. <see cref="CorreccionChecksum.CorregidoAutomaticamente"/>
    /// es true solo cuando la sustitucion completa cuadra con el digito verificador.
    /// <see cref="CorreccionChecksum.Ambiguo"/> nunca es true: aqui no hay eleccion posible.
    /// </returns>
    public static CorreccionChecksum Intentar(string? campo, char digito, CorreccionOpciones opciones)
    {
        var vacio = new CorreccionChecksum { Original = campo };

        if (!opciones.Habilitada) return vacio;
        if (string.IsNullOrEmpty(campo)) return vacio;

        // Si ya cuadra no hay nada que corregir. Importa comprobarlo antes: una lectura
        // correcta no debe salir nunca marcada como "corregida".
        if (MrzTd1.DigitoCorrecto(campo, digito)) return vacio;

        var candidata = new char[campo!.Length];
        var huboSustitucion = false;

        for (var i = 0; i < campo.Length; i++)
        {
            if (LetraADigito.TryGetValue(campo[i], out var reemplazo))
            {
                candidata[i] = reemplazo;
                huboSustitucion = true;
            }
            else
            {
                candidata[i] = campo[i];
            }
        }

        if (!huboSustitucion) return vacio;

        var variante = new string(candidata);

        // Si quedo alguna letra es que el OCR devolvio algo fuera del conjunto de
        // confusiones conocidas. No se fuerza: un campo numerico con una letra sigue mal
        // aunque el checksum cuadrara por casualidad.
        if (!variante.All(char.IsDigit)) return vacio;

        if (!MrzTd1.DigitoCorrecto(variante, digito)) return vacio;

        return new CorreccionChecksum
        {
            Original = campo,
            Candidatos = new[] { variante },
            CorregidoAutomaticamente = true,
        };
    }

    /// <summary>
    /// Intenta reparar un bloque de MRZ completo corrigiendo, uno a uno, los tres campos
    /// que tienen digito verificador propio.
    ///
    /// El digito compuesto NO se usa para corregir, solo para comprobar despues. Es el
    /// unico que cubre los datos opcionales, y por tanto el unico que protege el numero de
    /// 13 digitos del INE: si se tocara para hacerlo cuadrar se estaria destruyendo justo
    /// la garantia que se busca.
    ///
    /// La linea 3 no se toca nunca. Los nombres son alfabeticos, no tienen digito
    /// verificador propio y solo estan cubiertos por... nada: el compuesto de TD1 no
    /// incluye la linea 3. Cualquier "correccion" ahi seria adivinar.
    /// </summary>
    /// <returns>
    /// Las tres lineas con las correcciones inequivocas aplicadas, o las originales si no
    /// hubo ninguna. Nunca devuelve null: quien llame vuelve a parsear y a comprobar.
    /// </returns>
    public static string[] Reparar(IReadOnlyList<string> lineas, CorreccionOpciones opciones, out bool huboCorreccion)
    {
        huboCorreccion = false;

        if (lineas.Count != MrzTd1.LineasPorBloque) return lineas.ToArray();

        var l1 = lineas[0];
        var l2 = lineas[1];

        if (l1.Length != MrzTd1.LongitudLinea || l2.Length != MrzTd1.LongitudLinea) return lineas.ToArray();

        // Numero de documento: linea 1, posiciones 6-14, con su digito en la 15.
        var documento = Intentar(l1.Substring(5, 9), l1[14], opciones);
        if (documento.CorregidoAutomaticamente)
        {
            l1 = string.Concat(l1.AsSpan(0, 5), documento.Candidatos[0], l1.AsSpan(14));
            huboCorreccion = true;
        }

        // Fecha de nacimiento: linea 2, posiciones 1-6, digito en la 7.
        var nacimiento = Intentar(l2.Substring(0, 6), l2[6], opciones);
        if (nacimiento.CorregidoAutomaticamente)
        {
            l2 = string.Concat(nacimiento.Candidatos[0], l2.AsSpan(6));
            huboCorreccion = true;
        }

        // Fecha de vencimiento: linea 2, posiciones 9-14, digito en la 15.
        var vencimiento = Intentar(l2.Substring(8, 6), l2[14], opciones);
        if (vencimiento.CorregidoAutomaticamente)
        {
            l2 = string.Concat(l2.AsSpan(0, 8), vencimiento.Candidatos[0], l2.AsSpan(14));
            huboCorreccion = true;
        }

        return new[] { l1, l2, lineas[2] };
    }
}
