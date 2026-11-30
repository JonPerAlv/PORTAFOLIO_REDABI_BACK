using System.Text.RegularExpressions;
using Redabi.Curp.Modelo;

namespace Redabi.Curp.Validacion;

/// <summary>
/// Parte un nombre completo impreso en una sola linea usando la propia CURP como guia.
///
/// Por que hace falta: hay constancias que NO rotulan los apellidos por separado. Rotulan
/// "Nombre" y debajo la linea entera, "OSCAR GARCIA CONTRERAS". Medido sobre un lote de 12
/// documentos reales de ese formato, el modulo sacaba 3 campos de 9 y ninguno llegaba a
/// Valido, porque las tres cuartas partes del nombre se perdian en un solo campo.
///
/// Como se resuelve: las cuatro primeras posiciones de la CURP son la inicial del primer
/// apellido, su primera vocal interna, la inicial del segundo apellido y la inicial del
/// primer nombre. Eso es suficiente para decidir donde cortar. Se prueban todos los cortes
/// que respetan el orden y se acepta el resultado SOLO si exactamente uno cuadra.
///
/// La regla de "exactamente uno" no es prudencia teorica: es la misma politica que ya sigue
/// la correccion por digito verificador, y sobre los 12 documentos reales dio 9 particiones
/// unicas y CERO ambiguas. Cuando ninguna cuadra tampoco se inventa nada: se deja el nombre
/// como estaba y la verificacion 9 lo declara incoherente, que es justo la senal que
/// interesa: o el OCR leyo mal el nombre, o el nombre no corresponde a esa CURP.
///
/// Solo se contempla el orden NOMBRES APELLIDO1 APELLIDO2, que es el de las constancias
/// medidas. Admitir tambien el orden inverso duplicaria los candidatos y con ellos el
/// riesgo de una coincidencia unica pero equivocada, sin ninguna ganancia observada.
/// </summary>
public static class SeparadorNombre
{
    /// <summary>
    /// Particulas que no cuentan para la inicial: "DE LA CRUZ" da C, no D.
    /// </summary>
    private static readonly HashSet<string> Particulas = new(StringComparer.Ordinal)
    {
        "DE", "DEL", "LA", "LAS", "LOS", "Y", "MC", "MAC", "VAN", "VON", "DA", "DI",
    };

    /// <summary>
    /// Nombres que RENAPO se salta cuando hay mas de uno: "MARIA GUADALUPE" toma la G.
    /// </summary>
    private static readonly HashSet<string> NombresComunes = new(StringComparer.Ordinal)
    {
        "JOSE", "MARIA", "J", "MA",
    };

    /// <summary>
    /// Catalogo de palabras inconvenientes de RENAPO (Anexo 2 del instructivo normativo de
    /// la CURP). Cuando las cuatro iniciales forman una de estas, RENAPO cambia la SEGUNDA
    /// letra por X: COGE se asigna como CXGE.
    ///
    /// Sin esto el calculo daba COGE contra una CURP CXGE perfectamente leida, la particion
    /// no cuadraba y la verificacion 9 declaraba Falla un documento correcto.
    /// </summary>
    private static readonly HashSet<string> Inconvenientes = new(StringComparer.Ordinal)
    {
        "BACA", "BAKA", "BUEI", "BUEY", "CACA", "CACO", "CAGA", "CAGO", "CAKA", "CAKO",
        "COGE", "COGI", "COJA", "COJE", "COJI", "COJO", "COLA", "CULO", "FALO", "FETO",
        "GETA", "GUEI", "GUEY", "JETA", "JOTO", "KACA", "KACO", "KAGA", "KAGO", "KAKA",
        "KAKO", "KOGE", "KOGI", "KOJA", "KOJE", "KOJI", "KOJO", "KOLA", "KULO", "LILO",
        "LOCA", "LOCO", "LOKA", "LOKO", "MAME", "MAMO", "MEAR", "MEAS", "MEON", "MIAR",
        "MION", "MOCO", "MOKO", "MULA", "MULO", "NACA", "NACO", "PEDA", "PEDO", "PENE",
        "PIPI", "PITO", "POPO", "PUTA", "PUTO", "QULO", "RATA", "ROBA", "ROBE", "ROBO",
        "RUIN", "SENO", "TETA", "VACA", "VAGA", "VAGO", "VAKA", "VUEI", "VUEY", "WUEI",
        "WUEY",
    };

    private const string Vocales = "AEIOU";

    private static readonly Regex SoloLetras = new(
        @"^[A-Z]+$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    /// <summary>
    /// Devuelve la particion si y solo si hay exactamente una compatible con la CURP.
    /// Devuelve null si no hay ninguna, si hay mas de una, o si falta algun dato.
    /// </summary>
    public static NombrePartido? Separar(string? nombreCompleto, string? curp)
    {
        var clave = CurpEstructura.Normalizar(curp);
        if (clave.Length < 4) return null;

        var piezas = Piezas(nombreCompleto);

        // Con menos de dos piezas no hay nada que partir; con demasiadas, lo que hay en el
        // campo no es un nombre sino texto que el OCR arrastro de alrededor.
        if (piezas.Count < 2 || piezas.Count > 8) return null;

        // Dos pasadas, y el orden importa.
        //
        // RENAPO pone X en la posicion 3 cuando no hay segundo apellido, pero X es tambien
        // una inicial legitima. Cuando el segundo apellido empieza por X las dos lecturas
        // encajan a la vez ("MARTINEZ" + "XICOTENCATL", o "MARTINEZ XICOTENCATL" y ningun
        // segundo apellido) y la particion se declaraba ambigua sin serlo en la practica.
        //
        // Se busca primero entre las particiones CON segundo apellido, que es el caso
        // normal, y solo si ninguna cuadra se admiten las que lo dejan vacio. Dentro de
        // cada pasada se sigue exigiendo que la solucion sea unica.
        return Buscar(piezas, clave, conSegundoApellido: true)
               ?? Buscar(piezas, clave, conSegundoApellido: false);
    }

    /// <summary>
    /// La unica particion que cuadra, o null si no hay ninguna o hay mas de una.
    /// </summary>
    /// <param name="piezas">Palabras del nombre completo, en orden.</param>
    /// <param name="clave">CURP normalizada.</param>
    /// <param name="conSegundoApellido">
    /// true busca solo particiones que dejan un segundo apellido; false, solo las que lo
    /// dejan vacio.
    /// </param>
    private static NombrePartido? Buscar(
        IReadOnlyList<string> piezas, string clave, bool conSegundoApellido)
    {
        NombrePartido? unica = null;

        // i = donde acaban los nombres, j = donde acaba el primer apellido.
        for (var i = 1; i < piezas.Count; i++)
        {
            var desde = i + 1;
            var hasta = conSegundoApellido ? piezas.Count - 1 : piezas.Count;

            for (var j = desde; j <= hasta; j++)
            {
                if (conSegundoApellido && j >= piezas.Count) break;

                var candidata = new NombrePartido(
                    string.Join(" ", piezas.Take(i)),
                    string.Join(" ", piezas.Skip(i).Take(j - i)),
                    string.Join(" ", piezas.Skip(j)));

                if (!EstructuraPlausible(candidata)) continue;
                if (!Cuadra(candidata, clave)) continue;

                if (unica is not null) return null;   // ambigua dentro de su pasada
                unica = candidata;
            }
        }

        return unica;
    }

    /// <summary>
    /// Descarta cortes que ningun nombre real tendria, antes de mirar las iniciales.
    ///
    /// Hace falta porque las particulas de enlace se ignoran para calcular la inicial, y
    /// eso permite moverlas de grupo sin cambiar el resultado: "XAVIER | DE LA MATA |
    /// XICOTENCATL" y "XAVIER DE LA | MATA | XICOTENCATL" dan las mismas cuatro letras.
    /// Sin este filtro el reparto salia ambiguo y se descartaba, perdiendo un nombre que
    /// en realidad no tiene ninguna duda.
    ///
    /// Las dos reglas: un nombre de pila no empieza ni contiene particulas, y ningun grupo
    /// termina en una particula colgando.
    /// </summary>
    private static bool EstructuraPlausible(NombrePartido n)
    {
        var nombres = n.Nombres.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (nombres.Any(Particulas.Contains)) return false;

        return !TerminaEnParticula(n.Nombres)
               && !TerminaEnParticula(n.Paterno)
               && !TerminaEnParticula(n.Materno);
    }

    private static bool TerminaEnParticula(string parte)
    {
        var palabras = parte.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return palabras.Length > 0 && Particulas.Contains(palabras[^1]);
    }

    /// <summary>Las cuatro iniciales que esa particion implicaria, contra las de la CURP.</summary>
    private static bool Cuadra(NombrePartido n, string curp)
    {
        var paterno = SinParticulas(n.Paterno);
        var materno = SinParticulas(n.Materno);
        var nombres = SinParticulas(n.Nombres);

        var (letraPaterno, vocalPaterno) = InicialYVocal(paterno.FirstOrDefault());

        var letraMaterno = Inicial(materno.FirstOrDefault());
        var letraNombre = Inicial(PrimerNombreUtil(nombres));

        return string.CompareOrdinal(
                   Depurar(letraPaterno, vocalPaterno, letraMaterno, letraNombre), 0, curp, 0, 4) == 0;
    }

    /// <summary>Las cuatro iniciales tal como las asigna RENAPO, ya pasadas por el catalogo.</summary>
    private static string Depurar(char paterno, char vocal, char materno, char nombre)
    {
        var clave = new string(new[] { paterno, vocal, materno, nombre });
        return Inconvenientes.Contains(clave) ? new string(new[] { paterno, 'X', materno, nombre }) : clave;
    }

    /// <summary>
    /// Primer nombre que cuenta para la CURP: se salta JOSE o MARIA cuando hay mas de uno.
    /// </summary>
    private static string? PrimerNombreUtil(IReadOnlyList<string> nombres)
    {
        if (nombres.Count == 0) return null;
        if (nombres.Count > 1 && NombresComunes.Contains(nombres[0])) return nombres[1];
        return nombres[0];
    }

    /// <summary>
    /// Inicial y primera vocal interna. Sin apellido, o sin vocal interna, la letra es X,
    /// que es lo que pone RENAPO.
    ///
    /// Limitacion conocida: RENAPO transcribe la enie inicial como X, pero la
    /// normalizacion previa ya la ha convertido en N y aqui no hay forma de distinguirla.
    /// Un apellido que empiece por enie no se partira; el nombre se queda entero y la
    /// verificacion 9 lo marca como incoherente. Es raro y el efecto es pedir revision,
    /// no dar un dato por bueno.
    /// </summary>
    private static (char Inicial, char Vocal) InicialYVocal(string? apellido)
    {
        if (string.IsNullOrEmpty(apellido)) return ('X', 'X');

        var vocal = 'X';
        for (var i = 1; i < apellido!.Length; i++)
        {
            if (Vocales.IndexOf(apellido[i]) < 0) continue;
            vocal = apellido[i];
            break;
        }

        return (Inicial(apellido), vocal);
    }

    private static char Inicial(string? palabra)
        => string.IsNullOrEmpty(palabra) ? 'X' : palabra![0];

    /// <summary>Las palabras que cuentan, sin las particulas de enlace.</summary>
    private static IReadOnlyList<string> SinParticulas(string parte)
    {
        var palabras = parte.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var utiles = palabras.Where(p => !Particulas.Contains(p)).ToList();

        // Un apellido que sea SOLO particulas ("DE LA") no se puede vaciar del todo: se
        // deja como estaba para que la comparacion falle y no se acepte la particion.
        return utiles.Count > 0 ? utiles : palabras;
    }

    /// <summary>
    /// Comprueba unos apellidos y nombres YA SEPARADOS contra las cuatro letras iniciales
    /// de la CURP.
    ///
    /// Existe porque separar y comprobar son dos cosas distintas, y hasta ahora estaban
    /// pegadas: quien tenia el nombre ya repartido —el QR lo trae asi— no podia
    /// comprobarlo sin volver a juntarlo en una cadena y pedir que se repartiera otra vez.
    /// Ese viaje de ida y vuelta pierde justo lo que hacia falta: "FLOR DE LIS LOPEZ
    /// JIMENEZ" no tiene una particion unica, aunque el QR diga sin ambiguedad cual es, y
    /// el resultado era declarar Falla un documento perfectamente correcto.
    /// </summary>
    /// <summary>
    /// Las cuatro primeras letras de la CURP que corresponderian a un nombre YA repartido.
    /// Null si falta el primer apellido o algun nombre.
    ///
    /// Es la operacion inversa de <see cref="Coincide"/>: alli se tiene la CURP y se
    /// comprueba el nombre; aqui no hay CURP todavia y se construye la clave para poder
    /// BUSCARLA. La usa el lector de INE, que saca nombre, fecha de nacimiento y sexo de la
    /// MRZ y con eso arma el prefijo de 11 caracteres con el que localizar al productor.
    ///
    /// AVISO SOBRE SU FIABILIDAD, y es la razon de que el resultado no deba tratarse como
    /// dato firme: las posiciones 1 a 3 dependen de que el reparto entre apellido paterno y
    /// materno sea el correcto, y la MRZ del INE separa los dos apellidos con un SOLO '&lt;',
    /// igual que separa las palabras dentro de uno compuesto. "DE LA O RUIZ" es
    /// indistinguible de "DE" + "LA O RUIZ" mirando solo la MRZ. Medido sobre 41
    /// identificaciones reales, seis repartos salieron mal por esto.
    ///
    /// Lo que SI es firme son las posiciones 4 a 11 (inicial del primer nombre, fecha de
    /// nacimiento y sexo), porque no dependen del reparto. Quien busque deberia caer a un
    /// filtro por esas posiciones cuando la clave completa no encuentre a nadie.
    /// </summary>
    public static string? ClaveInicial(string? nombres, string? paterno, string? materno)
    {
        var piezasPaterno = SinParticulas(string.Join(" ", Piezas(paterno)));
        var piezasNombres = SinParticulas(string.Join(" ", Piezas(nombres)));

        if (piezasPaterno.Count == 0 || piezasNombres.Count == 0) return null;

        var (letraPaterno, vocalPaterno) = InicialYVocal(piezasPaterno[0]);
        var letraMaterno = Inicial(SinParticulas(string.Join(" ", Piezas(materno))).FirstOrDefault());
        var letraNombre = Inicial(PrimerNombreUtil(piezasNombres));

        return Depurar(letraPaterno, vocalPaterno, letraMaterno, letraNombre);
    }

    public static bool Coincide(string? nombres, string? paterno, string? materno, string? curp)
    {
        var clave = CurpEstructura.Normalizar(curp);
        if (clave.Length < 4) return false;

        if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(paterno)) return false;

        return Cuadra(
            new NombrePartido(
                string.Join(" ", Piezas(nombres)),
                string.Join(" ", Piezas(paterno)),
                string.Join(" ", Piezas(materno))),
            clave);
    }

    /// <summary>
    /// Palabras aprovechables del nombre completo: mayusculas, sin acentos y solo letras.
    /// Los restos que el OCR arrastra (numeros, simbolos) se descartan aqui.
    /// </summary>
    private static IReadOnlyList<string> Piezas(string? nombreCompleto)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto)) return Array.Empty<string>();

        return CatalogoEntidades.Normalizar(nombreCompleto!)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => SoloLetras.IsMatch(p))
            .ToList();
    }
}

/// <summary>Las tres partes de un nombre, una vez decidido donde cortaba.</summary>
public sealed record NombrePartido(string Nombres, string Paterno, string Materno);
