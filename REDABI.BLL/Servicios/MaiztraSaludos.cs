using REDABI.DTO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace REDABI.BLL.Servicios
{
    /// <summary>
    /// Catálogo de saludos de La Maíztra. El modelo nunca escribe en lenguas indígenas: el back
    /// elige aquí un saludo de alguna lengua que se habla en el lugar consultado y lo manda
    /// aparte. Solo entran frases con fuente o de uso muy documentado, y todas siguen pendientes
    /// de validar con técnicos hablantes; una lengua sin entrada simplemente no saluda.
    /// Varias lenguas cambian por variante (zapoteco, mixteco, chinanteco): la frase anota cuál.
    /// ponytail: lista en código para la demo; al integrarse, pasarla a un REDABI_Cat* para
    /// que el equipo la corrija sin desplegar.
    /// </summary>
    public static class MaiztraSaludos
    {
        // Clave: nombre de la lengua como lo regresan los SPs, sin acentos y en minúsculas.
        private static readonly Dictionary<string, List<REDABI_MaiztraSaludoDTO>> Catalogo = new()
        {
            // INALI, guía de pronunciación tseltal: "Lekuk sjulel a wo'tanik" = bienvenidos.
            ["tseltal"] = [new() { cTexto = "Lekuk sjulel a wo'tanik", cSignificado = "Bienvenidos", cLengua = "tseltal" }],
            ["maya"] = [new() { cTexto = "Bix a beel", cSignificado = "¿Cómo está?", cLengua = "maya" }],
            ["nahuatl"] = [new() { cTexto = "Niltze", cSignificado = "Hola", cLengua = "náhuatl" }],
            // Zapoteco del Istmo; en los valles y la sierra el saludo es otro.
            ["zapoteco"] = [new() { cTexto = "Padiuxi", cSignificado = "Hola", cLengua = "zapoteco del Istmo" }],
            // Pendientes, sin frase validada: tsotsil, mixteco, ch'ol, mazateco, tlapaneco,
            // chinanteco, tojolabal, zoque, mixe, chatino, amuzgo, cuicateco, chontal de Tabasco.
        };

        /// <summary>
        /// Un saludo al azar entre las lenguas del lugar que tienen entrada. Nulo si ninguna la
        /// tiene o si la consulta no trajo lenguas.
        /// </summary>
        public static REDABI_MaiztraSaludoDTO? Elegir(IEnumerable<string> lenguas)
        {
            var opciones = lenguas
                .Select(Normalizar)
                .Distinct()
                .Where(Catalogo.ContainsKey)
                .SelectMany(l => Catalogo[l])
                .ToList();
            return opciones.Count == 0 ? null : opciones[Random.Shared.Next(opciones.Count)];
        }

        /// <summary>Cualquier saludo del catálogo, para cuando el lugar no trae uno.</summary>
        public static REDABI_MaiztraSaludoDTO Cualquiera()
        {
            var todos = Catalogo.Values.SelectMany(l => l).ToList();
            return todos[Random.Shared.Next(todos.Count)];
        }

        private static string Normalizar(string texto)
        {
            var sb = new StringBuilder();
            foreach (var c in (texto ?? "").Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Trim().ToLowerInvariant();
        }
    }
}
