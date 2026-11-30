using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using UglyToad.PdfPig;

namespace REDABI.BLL.Servicios
{
    public class ResultadoValidacionPdf
    {
        public bool EsValido { get; set; } = true;
        public string Codigo { get; set; } = "OK";
        public string Mensaje { get; set; } = "Documento verificado exitosamente.";
        public List<string> PalabrasFaltantes { get; set; } = new List<string>();
        public bool EsDocumentoEscaneado { get; set; } = false;
        public string? HashSha256 { get; set; }
    }

    public interface IPdfValidationService
    {
        ResultadoValidacionPdf ValidarDocumentoProductor(IFormFile file, int iCveTipoDocumento, string? curpEsperada = null);
        ResultadoValidacionPdf ValidarDocumentoComunidad(IFormFile file, int iCveTipoDocumentoComunidad);
        ResultadoValidacionPdf ValidarCartaSembrandoVida(IFormFile file);
        ResultadoValidacionPdf ValidarFormatoSuspensionSembrandoVida(IFormFile file, int iTipoDocumento);
    }

    public class PdfValidationService : IPdfValidationService
    {
        // Frases clave ancla por TipoDocumento de Productor
        private static readonly Dictionary<int, List<string>> PalabrasClaveProductor = new Dictionary<int, List<string>>
        {
            // 1: CURP
            { 1, new List<string> { "CURP", "POBLACIÓN", "ESTADOS UNIDOS MEXICANOS" } },
            // 2: Acta de Nacimiento
            { 2, new List<string> { "REGISTRO CIVIL", "ACTA DE NACIMIENTO", "ESTADOS UNIDOS MEXICANOS" } },
            // 3: INE
            { 3, new List<string> { "INSTITUTO NACIONAL ELECTORAL", "CLAVE DE ELECTOR" } },
            // 4: Comprobante Domicilio
            { 4, new List<string> { "COMISIÓN FEDERAL DE ELECTRICIDAD", "FECHA", "SUMINISTRO", "TOTAL", "DOMICILIO" } }
        };

        // Frases clave ancla por TipoDocumento de Comunidad (Anexos)
        private static readonly Dictionary<int, List<string>> PalabrasClaveComunidad = new Dictionary<int, List<string>>
        {
            // Anexos estándar REDABI
            { 1, new List<string> { "CÉDULA DE CONTROL DOCUMENTAL", "EMR-MO-F01-CDC" } },
            { 2, new List<string> { "VALIDACIÓN TERRITORIAL DE PARCELA", "EMR-MO-F02-VTP" } },
            { 3, new List<string> { "ACTA DE INTEGRACIÓN DE LA COMUNIDAD MILPERA", "EMR-MO-F04-AICMC" } },
            { 4, new List<string> { "SOLICITUD DE SERVICIO DE DRONES AGRÍCOLAS", "EMR-MO-F07-SDA" } },
            { 5, new List<string> { "REPORTE MENSUAL DEL TÉCNICO TERRITORIAL", "EMR-MO-F08-RTT" } }
        };

        public ResultadoValidacionPdf ValidarDocumentoProductor(IFormFile file, int iCveTipoDocumento, string? curpEsperada = null)
        {
            return InspeccionarPdf(file, PalabrasClaveProductor.GetValueOrDefault(iCveTipoDocumento), curpEsperada);
        }

        public ResultadoValidacionPdf ValidarDocumentoComunidad(IFormFile file, int iCveTipoDocumentoComunidad)
        {
            return InspeccionarPdf(file, PalabrasClaveComunidad.GetValueOrDefault(iCveTipoDocumentoComunidad), null);
        }

        public ResultadoValidacionPdf ValidarCartaSembrandoVida(IFormFile file)
        {
            return InspeccionarPdf(file, null, null);
        }

        public ResultadoValidacionPdf ValidarFormatoSuspensionSembrandoVida(IFormFile file, int iTipoDocumento)
        {
            if (iTipoDocumento < 1 || iTipoDocumento > 4)
                return Rechazar("TIPO_INVALIDO", "El tipo de formato de suspensión no es válido.");

            if (file == null || file.Length == 0)
                return Rechazar("ARCHIVO_VACIO", "El archivo se encuentra vacío o es inválido.");

            string extension = Path.GetExtension(file.FileName ?? "").ToLowerInvariant();
            bool soloPdf = iTipoDocumento <= 2;

            if (soloPdf)
            {
                if (extension != ".pdf")
                    return Rechazar("EXTENSION_NO_PERMITIDA", "Este formato solo se acepta en PDF.");
            }
            else if (extension != ".pdf" && extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                return Rechazar("EXTENSION_NO_PERMITIDA", "Solo se aceptan archivos JPG, PNG o PDF.");
            }

            if (extension != ".pdf" && file.Length > 10 * 1024 * 1024)
                return Rechazar("TAMANIO_EXCEDIDO", "La imagen excede el tamaño máximo de 10 MB.");

            return InspeccionarPdf(file, null, null);
        }

        private static ResultadoValidacionPdf Rechazar(string codigo, string mensaje)
        {
            return new ResultadoValidacionPdf { EsValido = false, Codigo = codigo, Mensaje = mensaje };
        }

        private ResultadoValidacionPdf InspeccionarPdf(IFormFile file, List<string>? palabrasEsperadas, string? curpEsperada)
        {
            var res = new ResultadoValidacionPdf();

            if (file == null || file.Length == 0)
            {
                res.EsValido = false;
                res.Codigo = "ARCHIVO_VACIO";
                res.Mensaje = "El archivo se encuentra vacío o es inválido.";
                return res;
            }

            // Validación estricta de tamaño máximo (50 MB)
            const long maxFileSize = 50 * 1024 * 1024;
            if (file.Length > maxFileSize)
            {
                res.EsValido = false;
                res.Codigo = "TAMANIO_EXCEDIDO";
                res.Mensaje = "El archivo excede el tamaño máximo permitido de 50 MB.";
                return res;
            }

            // Calcular SHA-256 y extraer cabecera de magic bytes
            byte[] header = new byte[8];
            using (var stream = file.OpenReadStream())
            {
                int bytesRead = stream.Read(header, 0, Math.Min(8, (int)file.Length));
                if (bytesRead < 4)
                {
                    res.EsValido = false;
                    res.Codigo = "CABECERA_INVALIDA";
                    res.Mensaje = "El archivo es demasiado pequeño o está dañado.";
                    return res;
                }

                stream.Position = 0;
                using (var sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(stream);
                    res.HashSha256 = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                }
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            // Validar Magic Bytes según extensión permitida
            if (extension == ".pdf")
            {
                // PDF magic bytes: %PDF- (0x25, 0x50, 0x44, 0x46, 0x2D)
                if (header[0] != 0x25 || header[1] != 0x50 || header[2] != 0x44 || header[3] != 0x46 || header[4] != 0x2D)
                {
                    res.EsValido = false;
                    res.Codigo = "CABECERA_INVALIDA";
                    res.Mensaje = "El archivo no corresponde a un documento PDF válido (firma binaria incorrecta).";
                    return res;
                }
            }
            else if (extension == ".jpg" || extension == ".jpeg")
            {
                // JPEG magic bytes: FF D8 FF
                if (header[0] != 0xFF || header[1] != 0xD8 || header[2] != 0xFF)
                {
                    res.EsValido = false;
                    res.Codigo = "CABECERA_INVALIDA";
                    res.Mensaje = "El archivo no corresponde a una imagen JPEG válida.";
                    return res;
                }
                res.EsValido = true;
                res.EsDocumentoEscaneado = true;
                res.Codigo = "IMAGEN_DIRECTA";
                res.Mensaje = "Se cargó una imagen directamente. Registrado como documento escaneado.";
                return res;
            }
            else if (extension == ".png")
            {
                // PNG magic bytes: 89 50 4E 47
                if (header[0] != 0x89 || header[1] != 0x50 || header[2] != 0x4E || header[3] != 0x47)
                {
                    res.EsValido = false;
                    res.Codigo = "CABECERA_INVALIDA";
                    res.Mensaje = "El archivo no corresponde a una imagen PNG válida.";
                    return res;
                }
                res.EsValido = true;
                res.EsDocumentoEscaneado = true;
                res.Codigo = "IMAGEN_DIRECTA";
                res.Mensaje = "Se cargó una imagen directamente. Registrado como documento escaneado.";
                return res;
            }
            else
            {
                res.EsValido = false;
                res.Codigo = "EXTENSION_NO_PERMITIDA";
                res.Mensaje = "Solo se permiten documentos en formato PDF o imágenes (JPG, PNG).";
                return res;
            }

            try
            {
                string textoPdf = "";
                bool tieneImagenes = false;

                using (var stream = file.OpenReadStream())
                using (var pdf = PdfDocument.Open(stream))
                {
                    foreach (var page in pdf.GetPages())
                    {
                        textoPdf += " " + page.Text;
                        if (page.GetImages().Any())
                        {
                            tieneImagenes = true;
                        }
                    }
                }

                string textoLimpio = textoPdf.Trim().ToUpperInvariant();

                // Si no tiene texto pero contiene imágenes dentro, es un PDF escaneado (foto)
                if (string.IsNullOrWhiteSpace(textoLimpio))
                {
                    res.EsValido = true; // NO BLOQUEANTE
                    res.EsDocumentoEscaneado = true;
                    res.Codigo = "DOCUMENTO_FOTOGRAFIADO";
                    res.Mensaje = "El documento es un escaneo o fotografía en formato PDF. Registrado exitosamente para validación manual.";
                    return res;
                }

                // Si contiene texto digital, verificar frases ancla
                if (palabrasEsperadas != null && palabrasEsperadas.Count > 0)
                {
                    foreach (var palabra in palabrasEsperadas)
                    {
                        if (!textoLimpio.Contains(palabra.ToUpperInvariant()))
                        {
                            res.PalabrasFaltantes.Add(palabra);
                        }
                    }

                    if (res.PalabrasFaltantes.Count > 0)
                    {
                        res.EsValido = true; // NO BLOQUEANTE: Se carga pero con advertencia
                        res.Codigo = "ADVERTENCIA_TEXTO_DISCREPANTE";
                        res.Mensaje = $"Advertencia automática: El contenido del PDF no parece incluir las secciones habituales del formato ({string.Join(", ", res.PalabrasFaltantes.Take(2))}). Verifique manualmente.";
                        return res;
                    }
                }

                // Verificar CURP esperada si aplica
                if (!string.IsNullOrWhiteSpace(curpEsperada) && curpEsperada.Length >= 10)
                {
                    if (!textoLimpio.Contains(curpEsperada.ToUpperInvariant()))
                    {
                        res.EsValido = true; // NO BLOQUEANTE
                        res.Codigo = "ADVERTENCIA_CURP_DISCREPANTE";
                        res.Mensaje = $"Advertencia automática: La CURP esperada ({curpEsperada}) no coincide de forma exacta en el texto del documento.";
                        return res;
                    }
                }

                res.EsValido = true;
                res.Codigo = "VALIDADO_DIGITAL";
                res.Mensaje = "Documento verificado correctamente mediante coincidencia digital.";
                return res;
            }
            catch (Exception ex)
            {
                // Si el PDF está protegido o dañado, tampoco se bloquea
                res.EsValido = true;
                res.Codigo = "ADVERTENCIA_PDF_LECTURA";
                res.Mensaje = "El PDF fue subido pero no pudo ser analizado digitalmente por formato o protección.";
                return res;
            }
        }
    }
}
