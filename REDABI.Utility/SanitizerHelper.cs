using System;
using System.Text.RegularExpressions;

namespace REDABI.Utility
{
    public static class SanitizerHelper
    {
        private static readonly Regex ScriptTagRegex = new Regex(@"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex IframeTagRegex = new Regex(@"<iframe\b[^<]*(?:(?!<\/iframe>)<[^<]*)*<\/iframe>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex DangerousTagsRegex = new Regex(@"<\/?(embed|object|applet|style|meta|link|base|form|svg|math)[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex EventHandlersRegex = new Regex(@"(?i)\bon\w+\s*=\s*(?:[""'][^""']*[""']|[^\s>]+)", RegexOptions.Compiled);
        private static readonly Regex JavascriptProtocolRegex = new Regex(@"(?i)(javascript|vbscript|data):", RegexOptions.Compiled);

        public static string? SanitizeText(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            string sanitized = input;

            // 1. Eliminar bloques ejecutables completos de script e iframe
            sanitized = ScriptTagRegex.Replace(sanitized, string.Empty);
            sanitized = IframeTagRegex.Replace(sanitized, string.Empty);

            // 2. Eliminar etiquetas estructurales peligrosas
            sanitized = DangerousTagsRegex.Replace(sanitized, string.Empty);

            // 3. Eliminar manejadores de eventos JavaScript inline (onload, onerror, onclick, etc.)
            sanitized = EventHandlersRegex.Replace(sanitized, string.Empty);

            // 4. Eliminar pseudo-protocolos ejecutables (javascript:, vbscript:, data:)
            sanitized = JavascriptProtocolRegex.Replace(sanitized, string.Empty);

            // 5. Neutralizar cualquier etiqueta HTML residual abierta o cerrada
            if (sanitized.Contains('<') || sanitized.Contains('>'))
            {
                sanitized = Regex.Replace(sanitized, @"<(\/?\w+[^>]*)>", string.Empty);
                sanitized = sanitized.Replace("<", "&lt;").Replace(">", "&gt;");
            }

            return sanitized.Trim();
        }

        public static bool ContieneContenidoPeligroso(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return ScriptTagRegex.IsMatch(input)
                || IframeTagRegex.IsMatch(input)
                || DangerousTagsRegex.IsMatch(input)
                || EventHandlersRegex.IsMatch(input)
                || JavascriptProtocolRegex.IsMatch(input);
        }
    }
}
