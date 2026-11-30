using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.Utility;

namespace REDABI.BLL.Servicios
{
    public class ComunidadesService : IComunidadesService
    {
        private readonly IComunidadesRepository _repository;
        private readonly IProductorRepository _productorRepository;
        private readonly IREDABI_Repository _iREDABI_Repository;

        public ComunidadesService(IComunidadesRepository repository, IProductorRepository productorRepository, IREDABI_Repository iREDABI_Repository)
        {
            _repository = repository;
            _productorRepository = productorRepository;
            _iREDABI_Repository = iREDABI_Repository;
        }

        public async Task<List<REDABI_ComunidadesMilperaDTO>> Lista(int? iCveTecnico = null, bool bActivo = true)
        {
            return await _repository.Lista(iCveTecnico, bActivo);
        }

        public async Task<REDABI_ComunidadesMilperaDTO?> Detalle(int id)
        {
            return await _repository.Detalle(id);
        }

        public async Task<REDABI_ComunidadesMilperaDTO> Crear(REDABI_ComunidadesMilperaDTO modelo)
        {
            modelo.dFechaRegistro = DateTime.Now;
            modelo.bActivo = true;
            return await _repository.Crear(modelo);
        }

        public async Task<bool> Editar(REDABI_ComunidadesMilperaDTO modelo, string? ip = null, string? userAgent = null)
        {
            return await _repository.Editar(modelo, ip, userAgent);
        }

        public async Task<bool> Eliminar(int id, int usuarioBaja, string? ip = null, string? userAgent = null)
        {
            return await _repository.Eliminar(id, usuarioBaja, ip, userAgent);
        }

        public async Task<bool> Reactivar(int id, int? idUsuario = null)
        {
            return await _repository.Reactivar(id, idUsuario);
        }

        public async Task<REDABI_ComunidadCaracteristicasDTO> ObtenerCaracteristicas(int idComunidad)
        {
            return await _repository.ObtenerCaracteristicas(idComunidad);
        }

        public async Task<string> ObtenerSiguienteClave(int entidad, int municipio, string localidad)
        {
            return await _repository.ObtenerSiguienteClave(entidad, municipio, localidad);
        }

        public async Task<bool> MarcarExpedienteCompleto(int iCveComunidad, bool bCompleto)
        {
            return await _repository.MarcarExpedienteCompleto(iCveComunidad, bCompleto);
        }

        public async Task<byte[]> GenerarActaComiteWord(int idComunidad)
        {

            var datosComite = await _repository.ObtieneDatosComiteAnexoV(idComunidad);
            var datosAnexoV = await _repository.ObtieneDatosAnexoV(idComunidad);
            var datosProductores = await _productorRepository.Lista(datosComite.iCveTecnico);
            var productoresComunidad = datosProductores.FindAll(p => p.iCveComunidad == idComunidad);



            var tablaProd = new List<object[]>();
            int contador = 1;
            if (productoresComunidad != null)
            {
                foreach (var productor in productoresComunidad)
                {
                    string sexo = (!string.IsNullOrEmpty(productor.cCURP) && productor.cCURP.Length >= 11)
                        ? productor.cCURP.Substring(10, 1)
                        : "";
                    string nombreCompleto = $"{productor.cNombre ?? ""} {productor.cPrimerApellido ?? ""} {productor.cSegundoApellido ?? ""}".Trim();
                    tablaProd.Add(new object[] {
                        contador.ToString(),
                        nombreCompleto,
                        productor.cCURP ?? "",
                        sexo,
                        productor.cMunicipio ?? "",
                        productor.cLocalidadDesc ?? "",
                        string.IsNullOrEmpty(productor.cDescGrupoIndigena) ? "NINGUNO" : productor.cDescGrupoIndigena,
                        "" // Columna 8: Firma o huella
                    });
                    contador++;
                }
            }


            string templateName = "ANEXO_V_EMR-MO-F04-AICMC_ACTA_DE_INTEGRACION_CM_COMITE_COMUNITARIO.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            // Copiar el template a un MemoryStream para no modificar el archivo original
            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                // --- PASO 3: ABRIR EL DOCUMENTO Y REEMPLAZAR MARCADORES ---
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;
                    var fechaActual = datosAnexoV?.dFechaConstitucion ?? DateTime.Now;

                    // Reemplazar texto en párrafos y campos subrayados
                    // RV1: Clave de Comunidad en NEGRITAS y subrayado
                    ReemplazarTextoEnDocumento(body, "{{ID_COMUNIDAD}}", datosAnexoV?.cClaveComunidad, bold: true, underline: true);

                    // RV2: Campos autollenados subrayados
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD_DESC}}", datosAnexoV?.cLocalidad, false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoV?.cMunicipio, bold: false, underline: true);
                    // RV3 y RV8: Entidad "México" -> "Estado de México"
                    var entidadV = datosAnexoV?.cEntidad;
                    if (string.IsNullOrEmpty(entidadV) || entidadV.Contains("M") && entidadV.Contains("xico") || entidadV.ToUpper().Contains("MEXICO"))
                    {
                        entidadV = "Estado de México";
                    }
                    ReemplazarTextoEnDocumento(body, "{{ESTADO}}", entidadV, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{DIA}}", fechaActual.Day.ToString(), bold: false, underline: true);
                    // Imprimir el mes en letras
                    var nombreMes = fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX"));
                    ReemplazarTextoEnDocumento(body, "{{MES}}", nombreMes, bold: false, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{ANIO}}", fechaActual.Year.ToString(), bold: false, underline: true);

                    //ReemplazarTextoEnDocumento(body, "{{HORA}}", fechaActual.Hour.ToString(), bold: false, underline: true);
                    //ReemplazarTextoEnDocumento(body, "{{MIN}}", fechaActual.Minute.ToString(), bold: false, underline: true);


                    ReemplazarTextoEnDocumento(body, "{{COMUNIDAD}}", datosAnexoV?.cNombreComunidad, underline: true);




                    // RV4: Número de integrantes en NEGRITAS y subrayado
                    ReemplazarTextoEnDocumento(body, "{{TOTAL_ASISTENTES}}", datosAnexoV?.TotalProductores.ToString(), bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TOTAL_PRODUCTORES}}", datosAnexoV?.TotalProductores.ToString(), bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TOTAL_HOMBRES}}", datosAnexoV?.TotalHombres.ToString(), bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TOTAL_MUJERES}}", datosAnexoV?.TotalMujeres.ToString(), bold: true, underline: true);

                    // RV6: Superficie total de parcelas de los productores
                    ReemplazarTextoEnDocumento(body, "{{SUPERFICIE}}", datosAnexoV?.dSuperficieAproximada.ToString("0.0"), underline: true);
                    ReemplazarTextoEnDocumento(body, "{{NOMBRE_LOCALES}}", datosAnexoV?.cNombresLocales ?? string.Empty, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{CLASES_LOCALES}}", datosAnexoV?.iNumeroClasesLocales != null ? datosAnexoV.iNumeroClasesLocales.Value.ToString() : string.Empty, underline: true);

                    // RV7: Checkboxes limpios sin símbolos raros
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SISTEMA_MILPA}}", datosAnexoV?.iCveCultivoPredominante == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_MONOCULTIVO}}", datosAnexoV?.iCveCultivoPredominante == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_AMBOS_SISTEMAS}}", datosAnexoV?.iCveCultivoPredominante == 3);

                    ReemplazarTextoEnDocumento(body, "{{TECNICO}}", datosComite?.TECNICO, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{GUARDIAN}}", datosComite?.GUARDIAN, underline: true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_PARTICIPA}}", datosComite?.iCveEstatusGuardian == 1);

                    ReemplazarTextoEnDocumento(body, "{{PRES_TITU}}", datosComite?.PRES_TITU, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{PRES_SUP}}", datosComite?.PRES_SUP, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{SECR_TITU}}", datosComite?.SECR_TITU, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{SECR_SUP}}", datosComite?.SECR_SUP, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TES_TITU}}", datosComite?.TES_TITU, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TES_SUP}}", datosComite?.TES_SUP, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOC1_TITU}}", datosComite?.VOC1_TITU, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOC1_SUP}}", datosComite?.VOC1_SUP, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOC2_TITU}}", datosComite?.VOC2_TITU, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOC2_SUP}}", datosComite?.VOC2_SUP, underline: true);

                    ReemplazarTextoEnDocumento(body, "{{FECHA}}", fechaActual.ToString("dd/MM/yyyy"), underline: true);

                    // Llenar la tabla de integrantes
                    LlenarTablaIntegrantes(body, tablaProd);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        private void ReemplazarTextoEnDocumento2(Body body, string placeholder, string value, bool bold = false, bool underline = false)
        {
            var replacement = value ?? string.Empty;

            foreach (var paragraph in body.Descendants<Paragraph>())
            {
                var fullText = paragraph.InnerText;
                if (!fullText.Contains(placeholder)) continue;

                var runs = paragraph.Elements<Run>().ToList();
                if (runs.Count == 0) continue;

                var combinedText = string.Join("", runs.Select(r => r.InnerText));
                if (!combinedText.Contains(placeholder)) continue;

                int index = combinedText.IndexOf(placeholder);
                string textBefore = combinedText.Substring(0, index);
                string textAfter = combinedText.Substring(index + placeholder.Length);

                paragraph.RemoveAllChildren<Run>();

                if (!string.IsNullOrEmpty(textBefore))
                {
                    var runBefore = new Run(new Text(textBefore) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });
                    paragraph.Append(runBefore);
                }

                var runValue = new Run(new Text(replacement) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });
                if (bold || underline)
                {
                    runValue.RunProperties = new RunProperties();
                    if (bold) runValue.RunProperties.Append(new Bold());
                    if (underline) runValue.RunProperties.Append(new Underline() { Val = UnderlineValues.Single });
                }
                paragraph.Append(runValue);

                if (!string.IsNullOrEmpty(textAfter))
                {
                    var runAfter = new Run(new Text(textAfter) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });
                    paragraph.Append(runAfter);
                }
            }
        }

        private void ReemplazarTextoEnDocumento(Body body, string placeholder, string value, bool bold = false, bool underline = false)
        {
            var replacement = value ?? string.Empty;

            // Prevención de bucle infinito en caso de que el valor de reemplazo contenga la misma etiqueta
            if (replacement.Contains(placeholder)) return;

            foreach (var paragraph in body.Descendants<Paragraph>().ToList())
            {
                // Procesar mientras el párrafo siga conteniendo la etiqueta (útil si la etiqueta aparece 2 veces en el mismo párrafo)
                while (paragraph.InnerText.Contains(placeholder))
                {
                    var runs = paragraph.Elements<Run>().ToList();
                    int matchIndex = paragraph.InnerText.IndexOf(placeholder);

                    int currentIndex = 0;
                    Run startRun = null;
                    Run endRun = null;
                    int startRunCharIndex = 0;
                    int endRunCharIndex = 0;

                    // 1. Identificar en qué Run empieza y termina la etiqueta
                    foreach (var run in runs)
                    {
                        int runLength = run.InnerText.Length;

                        if (startRun == null && currentIndex + runLength > matchIndex)
                        {
                            startRun = run;
                            startRunCharIndex = matchIndex - currentIndex;
                        }
                        if (startRun != null && currentIndex + runLength >= matchIndex + placeholder.Length)
                        {
                            endRun = run;
                            endRunCharIndex = (matchIndex + placeholder.Length) - currentIndex;
                            break;
                        }
                        currentIndex += runLength;
                    }

                    if (startRun == null || endRun == null) break;

                    // 2. Crear los nuevos Runs reconstruyendo el texto
                    var runBefore = new Run();
                    if (startRun.RunProperties != null) runBefore.RunProperties = (RunProperties)startRun.RunProperties.CloneNode(true);
                    string textBefore = startRun.InnerText.Substring(0, startRunCharIndex);
                    if (!string.IsNullOrEmpty(textBefore)) runBefore.AppendChild(new Text(textBefore) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });

                    var runValue = new Run(new Text(replacement) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });

                    // Heredamos las propiedades originales y añadimos Negrita/Subrayado
                    if (startRun.RunProperties != null) runValue.RunProperties = (RunProperties)startRun.RunProperties.CloneNode(true);
                    if (bold || underline)
                    {
                        if (runValue.RunProperties == null) runValue.RunProperties = new RunProperties();
                        if (bold)
                        {
                            runValue.RunProperties.RemoveAllChildren<Bold>(); // Limpiar previo por seguridad
                            runValue.RunProperties.Append(new Bold());
                        }
                        if (underline)
                        {
                            runValue.RunProperties.RemoveAllChildren<Underline>();
                            runValue.RunProperties.Append(new Underline() { Val = UnderlineValues.Single });
                        }
                    }

                    var runAfter = new Run();
                    if (endRun.RunProperties != null) runAfter.RunProperties = (RunProperties)endRun.RunProperties.CloneNode(true);
                    string textAfter = endRun.InnerText.Substring(endRunCharIndex);
                    if (!string.IsNullOrEmpty(textAfter)) runAfter.AppendChild(new Text(textAfter) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });

                    // 3. Encontrar y remover ÚNICAMENTE los Runs que contenían el placeholder
                    bool removing = false;
                    var runsToRemove = new List<Run>();
                    foreach (var run in runs)
                    {
                        if (run == startRun) removing = true;
                        if (removing) runsToRemove.Add(run);
                        if (run == endRun) break;
                    }

                    OpenXmlElement refNode = runsToRemove.Last().NextSibling();
                    foreach (var r in runsToRemove) r.Remove();

                    // 4. Insertar los nuevos fragmentos en la posición correcta
                    if (refNode != null)
                    {
                        if (runBefore.Elements<Text>().Any()) paragraph.InsertBefore(runBefore, refNode);
                        paragraph.InsertBefore(runValue, refNode);
                        if (runAfter.Elements<Text>().Any()) paragraph.InsertBefore(runAfter, refNode);
                    }
                    else
                    {
                        if (runBefore.Elements<Text>().Any()) paragraph.AppendChild(runBefore);
                        paragraph.AppendChild(runValue);
                        if (runAfter.Elements<Text>().Any()) paragraph.AppendChild(runAfter);
                    }
                }
            }
        }
        public async Task<byte[]> GenerarActaComitePdf(int idComunidad)
        {
            byte[] wordBytes = await GenerarActaComiteWord(idComunidad);
            return ConvertDocxToPdfWithWordCom(wordBytes);
        }

        private static byte[] ConvertDocxToPdfWithWordCom(byte[] docxBytes)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY") ?? string.Empty);
            using (MemoryStream inputStream = new MemoryStream(docxBytes))
            {
                using (Syncfusion.DocIO.DLS.WordDocument wordDoc = new Syncfusion.DocIO.DLS.WordDocument(inputStream, Syncfusion.DocIO.FormatType.Docx))
                {
                    using (Syncfusion.DocIORenderer.DocIORenderer renderer = new Syncfusion.DocIORenderer.DocIORenderer())
                    {
                        using (Syncfusion.Pdf.PdfDocument pdfDoc = renderer.ConvertToPDF(wordDoc))
                        {
                            using (MemoryStream outputStream = new MemoryStream())
                            {
                                pdfDoc.Save(outputStream);
                                return outputStream.ToArray();
                            }
                        }
                    }
                }
            }
        }

        private void ReemplazarCheckboxEnDocumento(Body body, string placeholder, bool value)
        {
            var symbol = value ? "☒" : "☐";
            foreach (var text in body.Descendants<Text>())
            {
                if (text.Text.Contains("☐ " + placeholder))
                {
                    text.Text = text.Text.Replace("☐ " + placeholder, symbol);
                }
                else if (text.Text.Contains("☐" + placeholder))
                {
                    text.Text = text.Text.Replace("☐" + placeholder, symbol);
                }
                else if (text.Text.Contains(placeholder))
                {
                    text.Text = text.Text.Replace(placeholder, symbol);
                }
            }

            foreach (var paragraph in body.Descendants<Paragraph>())
            {
                var fullText = paragraph.InnerText;
                if (fullText.Contains(placeholder))
                {
                    var texts = paragraph.Descendants<Text>().ToList();
                    if (texts.Count > 0)
                    {
                        var replaced = fullText
                            .Replace("☐ " + placeholder, symbol)
                            .Replace("☐" + placeholder, symbol)
                            .Replace(placeholder, symbol);
                        texts[0].Text = replaced;
                        for (int i = 1; i < texts.Count; i++)
                        {
                            texts[i].Text = string.Empty;
                        }
                    }
                }
            }
        }

        private void LimpiarEtiquetasRestantesEnDocumento(Body body)
        {
            var regexTags = new System.Text.RegularExpressions.Regex(@"\{\{[^}]+\}\}|\{[A-Za-z0-9_]+\}");
            foreach (var text in body.Descendants<Text>())
            {
                if (regexTags.IsMatch(text.Text))
                {
                    text.Text = regexTags.Replace(text.Text, string.Empty);
                }
            }
            foreach (var paragraph in body.Descendants<Paragraph>())
            {
                var fullText = paragraph.InnerText;
                if (regexTags.IsMatch(fullText))
                {
                    var texts = paragraph.Descendants<Text>().ToList();
                    if (texts.Count > 0)
                    {
                        texts[0].Text = regexTags.Replace(fullText, string.Empty);
                        for (int i = 1; i < texts.Count; i++)
                        {
                            texts[i].Text = string.Empty;
                        }
                    }
                }
            }
        }

        private void LlenarTablaIntegrantes(Body body, List<object[]> integrantes)
        {
            Table tabla = body.Elements<Table>().LastOrDefault();
            if (tabla == null) return;

            TableRow filaPlantilla = tabla.Elements<TableRow>().ElementAtOrDefault(1);
            if (filaPlantilla == null) return;

            // Clonar la fila plantilla antes de remover
            TableRow filaClonadaBase = (TableRow)filaPlantilla.CloneNode(true);

            // Limpiar filas existentes de la plantilla (conservar solo cabecera index 0)
            var filasParaEliminar = tabla.Elements<TableRow>().Skip(1).ToList();
            foreach (var fila in filasParaEliminar)
            {
                fila.Remove();
            }

            if (integrantes == null || integrantes.Count == 0) return;

            // Agregar una fila por cada integrante
            foreach (var integranteData in integrantes)
            {
                TableRow nuevaFila = (TableRow)filaClonadaBase.CloneNode(true);
                var celdas = nuevaFila.Elements<TableCell>().ToList();

                for (int i = 0; i < celdas.Count; i++)
                {
                    var value = (i < integranteData.Length && integranteData[i] != null)
                        ? integranteData[i].ToString()
                        : string.Empty;

                    var paragraph = celdas[i].Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>().FirstOrDefault();
                    if (paragraph == null)
                    {
                        paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                        celdas[i].Append(paragraph);
                    }

                    paragraph.RemoveAllChildren<DocumentFormat.OpenXml.Wordprocessing.Run>();
                    var run = new DocumentFormat.OpenXml.Wordprocessing.Run();
                    run.Append(new DocumentFormat.OpenXml.Wordprocessing.Text(value) { Space = DocumentFormat.OpenXml.FileFormatVersions.Office2010 != 0 ? DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve : DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });

                    // RV9 y RV13: Dejar 3 renglones en la casilla de Firma o huella para firmar o poner huella
                    if (i == 7 || i == celdas.Count - 1)
                    {
                        run.Append(new DocumentFormat.OpenXml.Wordprocessing.Break());
                        run.Append(new DocumentFormat.OpenXml.Wordprocessing.Break());
                        run.Append(new DocumentFormat.OpenXml.Wordprocessing.Break());
                    }

                    paragraph.Append(run);
                }

                tabla.Append(nuevaFila);
            }
        }

        public async Task<byte[]> GenerarValidacionTerritorialParcelaAnexoIII(int iCveParcela)
        {
            var datosAnexoIII = await _repository.ObtieneDatosAnexoIII(iCveParcela);
            if (datosAnexoIII == null)
            {
                throw new Exception($"No se encontraron datos para la parcela {iCveParcela}");
            }

            string templateName = "ANEXO_III_EMR-MO-F02-VTP_VALIDACION_TERRITORIAL_PARCELA.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;
                    var fechaActual = DateTime.Now;
                    var nombreMes = fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX"));

                    string folioExpediente = datosAnexoIII.iFolioAnexo != null
                        ? datosAnexoIII.iFolioAnexo.Value.ToString().PadLeft(7, '0')
                        : iCveParcela.ToString().PadLeft(7, '0');

                    ReemplazarTextoEnDocumento(body, "{{FOLIO_EXPEDIENTE}}", folioExpediente);
                    var entIII = datosAnexoIII.cDescEntidadFederativa ?? "";
                    if (entIII == "México" || entIII == "MEXICO") entIII = "Estado de México";
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", entIII, false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoIII.cDescMunicipio ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoIII.cLocalidad ?? "", false, true);

                    ReemplazarTextoEnDocumento(body, "{{PRODUCTOR}}", datosAnexoIII.cNombreProductor ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{CURP_PRODUCTOR}}", datosAnexoIII.cCURP ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{TELEFONO_PRODUCTOR}}", datosAnexoIII.cTelefonoMovil ?? "", false, true);

                    ReemplazarTextoEnDocumento(body, "{{NOMBRE_PREDIO}}", datosAnexoIII.cNombrePredio ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{LATITUD}}", datosAnexoIII.dLatitud.ToString());
                    ReemplazarTextoEnDocumento(body, "{{LONGITUD}}", datosAnexoIII.dLongitud.ToString());
                    ReemplazarTextoEnDocumento(body, "{{ALTITUD}}", datosAnexoIII.dAltitud.HasValue ? datosAnexoIII.dAltitud.Value.ToString() : "");
                    var supVal = datosAnexoIII.dSuperficie > 5 ? 5 : datosAnexoIII.dSuperficie;
                    ReemplazarTextoEnDocumento(body, "{{SUPERFICIE}}", supVal.ToString("0.00"));

                    // Tenencia de la tierra
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_POSESION_EJIDAL}}", datosAnexoIII.iCvePosesion == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_POSESION_COMUNAL}}", datosAnexoIII.iCvePosesion == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_POSESION_PEQUENA}}", datosAnexoIII.iCvePosesion == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_POSESION_OTRO}}", datosAnexoIII.iCvePosesion > 3);
                    ReemplazarTextoEnDocumento(body, "{{OTRO_POSESION}}", datosAnexoIII.cOtroRegimenPosesion ?? "");

                    // Instrumento juridico
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_ARRENDAMIENTO}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_COMODATO}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_USUFRUCTO}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_APARCERIA}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 4);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_MEDIERIA}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 5);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_INST_OTRO}}", datosAnexoIII.iCveInstrumentoAcreditaPosesion == 6);
                    ReemplazarTextoEnDocumento(body, "{{OTRO_CONTRATO}}", datosAnexoIII.cOtroTipoContrato ?? "");

                    // Topoforma
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_TOPO_PLANICIE}}", datosAnexoIII.iCveTopoforma == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_TOPO_LOMERIO}}", datosAnexoIII.iCveTopoforma == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_TOPO_LADERA_MOD}}", datosAnexoIII.iCveTopoforma == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_TOPO_LADERA_FUERTE}}", datosAnexoIII.iCveTopoforma == 4);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_TOPO_ESCARPADO}}", datosAnexoIII.iCveTopoforma == 5);

                    // Tipo de suelo
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_ARENOSO}}", datosAnexoIII.iCveTipoSuelo == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_FRANCO}}", datosAnexoIII.iCveTipoSuelo == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_ARCILLOSO}}", datosAnexoIII.iCveTipoSuelo == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_PEDREGOSO}}", datosAnexoIII.iCveTipoSuelo == 4);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_SOMERO}}", datosAnexoIII.iCveTipoSuelo == 5);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_SUELO_OTRO}}", datosAnexoIII.iCveTipoSuelo == 6);

                    // Regimen hidrico
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_REGIMEN_TEMPORAL}}", datosAnexoIII.iCveRegimenHidrico == 1 || datosAnexoIII.iCveRegimenHidrico == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_REGIMEN_RIEGO}}", datosAnexoIII.iCveRegimenHidrico == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_REGIMEN_HUMEDAD}}", datosAnexoIII.iCveRegimenHidrico == 4);

                    // Estado del terreno
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_ESTABLECIDO}}", datosAnexoIII.iCveEstadoTerreno == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_PREPARADO}}", datosAnexoIII.iCveEstadoTerreno == 2);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_DESCANSO}}", datosAnexoIII.iCveEstadoTerreno == 3);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_ACAHUAL}}", datosAnexoIII.iCveEstadoTerreno == 4);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_PASTIZAL}}", datosAnexoIII.iCveEstadoTerreno == 5);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ESTADO_VEGETACION}}", datosAnexoIII.iCveEstadoTerreno == 6);

                    // Restriccion ambiental
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_RESTRICCION_VEGETACION}}", datosAnexoIII.bPredioVegetacionNatural == true);

                    // Cultivo presente
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_CULTIVO_MAIZ_NATIVO}}", datosAnexoIII.iPorcentajeMaizNativo > 0);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_CULTIVO_MAIZ_HIBRIDO}}", datosAnexoIII.iPorcentajeMaizHibrido > 0);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_CULTIVO_MILPA}}", datosAnexoIII.iCveSistemaCultivo == 1);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_CULTIVO_OTRO}}", !string.IsNullOrWhiteSpace(datosAnexoIII.otrosCultivos));
                    ReemplazarTextoEnDocumento(body, "{{OTROS_CULTIVOS}}", datosAnexoIII.otrosCultivos ?? "");

                    // Cultivos asociados
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ASOCIADO_FRIJOL}}", datosAnexoIII.bFrijol == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ASOCIADO_CALABAZA}}", datosAnexoIII.bCalabaza == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ASOCIADO_CHILE}}", datosAnexoIII.bChile == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ASOCIADO_QUELITES}}", datosAnexoIII.bQuelites == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ASOCIADO_OTRO}}", datosAnexoIII.bOtros == true || !string.IsNullOrWhiteSpace(datosAnexoIII.otrosCultivos));

                    // Criterios de elegibilidad
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ELEG_COBERTURA}}", datosAnexoIII.bParcelaDentroCobertura != false);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ELEG_EXISTE}}", datosAnexoIII.bParcelaExiste != false);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ELEG_SUPERFICIE}}", datosAnexoIII.bSuperficieCorresponde != false);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ELEG_DESTINO_MAIZ}}", datosAnexoIII.bParcelaDestinaMaiz != false);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_ELEG_DESARROLLA_ACT}}", datosAnexoIII.bPersonaDesarrollaActividades != false);

                    // Evidencias
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_EVID_FOTOS}}", datosAnexoIII.bFotografias == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_EVID_CROQUIS}}", datosAnexoIII.bCroquis == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_EVID_POLIGONO}}", datosAnexoIII.bPoligono == true);
                    ReemplazarTextoEnDocumento(body, "{{NUM_EVIDENCIAS}}", datosAnexoIII.iNumeroEvidencias.HasValue ? datosAnexoIII.iNumeroEvidencias.Value.ToString() : "");

                    // Observaciones
                    ReemplazarTextoEnDocumento(body, "{{OBSERVACIONES}}", datosAnexoIII.cObservaciones ?? "Sin observaciones.", false, true);

                    // Resultado validacion
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_RESULT_VERIFICADA}}", datosAnexoIII.bInformacionVerificada == true || datosAnexoIII.bInconsistencias != true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_RESULT_INCONSISTENCIAS}}", datosAnexoIII.bInconsistencias == true);
                    ReemplazarCheckboxEnDocumento(body, "{{CHK_RESULT_REQUIERE_INFO}}", datosAnexoIII.bRequiereInformacion == true);

                    // Fechas y firmas
                    string strFechaVisita = datosAnexoIII.dFechaVisita.HasValue
                        ? datosAnexoIII.dFechaVisita.Value.ToString("dd/MM/yyyy")
                        : string.Empty;
                    string strFechaPresencia = datosAnexoIII.dFechaPresencia.HasValue
                        ? datosAnexoIII.dFechaPresencia.Value.ToString("dd/MM/yyyy")
                        : string.Empty;

                    ReemplazarTextoEnDocumento(body, "{{FECHA_VISITA}}", strFechaVisita);
                    ReemplazarTextoEnDocumento(body, "{{TECNICO}}", datosAnexoIII.cNombreTecnico ?? "");
                    ReemplazarTextoEnDocumento(body, "{{FECHA}}", strFechaPresencia);

                    // Limpieza final de cualquier etiqueta no reemplazada
                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        public async Task<byte[]> GenerarValidacionTerritorialParcelaAnexoIIIPdf(int iCveParcela)
        {
            byte[] wordBytes = await GenerarValidacionTerritorialParcelaAnexoIII(iCveParcela);
            return ConvertDocxToPdfWithWordCom(wordBytes);
        }

        public async Task<byte[]> GenerarConvenioConcertacionAnexoVIIPdf(int idComunidad)
        {
            byte[] wordBytes = await GenerarConvenioConcertacionAnexoVII(idComunidad);
            return ConvertDocxToPdfWithWordCom(wordBytes);
        }

        public async Task<byte[]> GenerarConvenioConcertacionAnexoVII(int idComunidad)
        {
            var datosAnexoVII = await _repository.ObtieneDatosAnexoVII(idComunidad);
            if (datosAnexoVII == null)
            {
                throw new Exception($"No se encontraron datos de comunidad para el id {idComunidad}");
            }

            int[] grupoChis = new int[] { 7, 20, 12, 31, 22 };
            string templateName = grupoChis.Contains(datosAnexoVII.iCveEntidadFederativa)
                ? "FORMATO_EMR-MO-F05-CCM_Chis-Oax-Gro-Yuc-Qro.docx"
                : "FORMATO_EMR-MO-F05-CCM_EDOMEX-Cam-Tab.docx";

            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla del Anexo VII en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;
                    var fechaActual = datosAnexoVII.dFechaConvenio ?? DateTime.Now;
                    var nombreMes = fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX"));
                    var diaStr = fechaActual.Day.ToString();
                    var anioStr = fechaActual.Year.ToString();

                    string folioConvenio = !string.IsNullOrWhiteSpace(datosAnexoVII.cFolioConvenio)
                        ? datosAnexoVII.cFolioConvenio
                        : $"{datosAnexoVII.iCveEntidadFederativa.ToString().PadLeft(3, '0')}-{datosAnexoVII.iCveComunidad.ToString().PadLeft(4, '0')}";

                    string entStr = datosAnexoVII.cDescEntidadFederativa ?? "";
                    if (entStr.Equals("México", StringComparison.OrdinalIgnoreCase) || entStr.Equals("MEXICO", StringComparison.OrdinalIgnoreCase))
                    {
                        entStr = "Estado de México";
                    }

                    ReemplazarTextoEnDocumento(body, "{{FOLIO_CONVENIO}}", folioConvenio, bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{REPRESENTANTE_ESTATAL}}", datosAnexoVII.cRepresentanteEstatal ?? "MTRO. YVES EDUARDO GONZÁLEZ VILLA", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{OFICIO_ACREDITACION}}", datosAnexoVII.cOficioAcreditacion ?? "OF-2026-001", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TECNICO}}", datosAnexoVII.cNombreTecnico ?? "", bold: true, underline: true);

                    ReemplazarTextoEnDocumento(body, "{{COMUNIDAD}}", datosAnexoVII.cNombreComunidad ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{CLAVE_COMUNIDAD}}", datosAnexoVII.cClaveComunidad ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoVII.cLocalidad ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoVII.cDescMunicipio ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", entStr, bold: true, underline: true);

                    ReemplazarTextoEnDocumento(body, "{{PRESIDENTE}}", datosAnexoVII.cNombrePresidente ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{SECRETARIO}}", datosAnexoVII.cNombreSecretario ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{TESORERO}}", datosAnexoVII.cNombreTesorero ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOCAL1}}", datosAnexoVII.cNombreVocal1 ?? "", bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{VOCAL2}}", datosAnexoVII.cNombreVocal2 ?? "", bold: true, underline: true);

                    ReemplazarTextoEnDocumento(body, "{{DIA}}", diaStr, bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{MES}}", nombreMes, bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{ANIO}}", anioStr, bold: true, underline: true);

                    ReemplazarTextoEnDocumento(body, "{{MONTO_NUMERO}}", datosAnexoVII.dMontoSubsidio.ToString("N2"), bold: true, underline: true);
                    ReemplazarTextoEnDocumento(body, "{{MONTO_LETRA}}", datosAnexoVII.cMontoSubsidioLetra ?? "CIENTO CINCUENTA MIL PESOS 00/100 M.N.", bold: true, underline: true);

                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        public async Task<REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO?> ObtenerDatosAnexoVII(int idComunidad)
        {
            return await _repository.ObtieneDatosAnexoVII(idComunidad);
        }

        public async Task<bool> GuardarAnexoVII(REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO modelo)
        {
            return await _repository.GuardarAnexoVII(modelo);
        }

        public async Task<List<REDABI_ParcelaProductorComunidadDTO>> ObtenerParcelasProductoresComunidad(int iCveComunidad)
        {
            return await _repository.ObtenerParcelasProductoresComunidad(iCveComunidad);
        }

        public async Task<byte[]> GenerarAnexoII(int iCveProductor, int iCveComunidad)
        {
            var datosAnexoII = await _repository.ObtieneDatosAnexoII(iCveComunidad);
            if (datosAnexoII == null)
                throw new Exception("Datos del Anexo II no encontrados.");

            string templateName = "ANEXO_II.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;

                    DateTime fechaActual = DateTime.Now;
                    //ReemplazarTextoEnDocumento(body, "{{FOLIO_EXPEDIENTE}}", folioExpediente);
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", datosAnexoII.cDescEntidadFederativa ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoII.cDescMunicipio ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoII.cDescLocalidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{FECHA_REGISTRO}}", fechaActual.ToString("dd/MM/yyyy"), false, true);

                    ReemplazarTextoEnDocumento(body, "{{PRODUCTOR}}", datosAnexoII.cNombreProductor ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{CURP_PRODUCTOR}}", datosAnexoII.cCurpProd ?? "", false, true);


                    ReemplazarTextoEnDocumento(body, "{{TECNICO}}", datosAnexoII.cNombreTecnico ?? "");


                    // Limpieza final de cualquier etiqueta no reemplazada
                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        public async Task<byte[]> GenerarAnexoXVII(int iCveProductor)
        {
            var datosAnexoXVII = await _repository.ObtieneDatosAnexoXVII(iCveProductor);
            if (datosAnexoXVII == null)
                throw new Exception("Datos del Anexo XVII no encontrados.");
            if (datosAnexoXVII.dFechaSolicitud == null)
                throw new Exception("Guarda la fecha de solicitud antes de generar el Anexo XVII.");
            if (string.IsNullOrEmpty(datosAnexoXVII.cNumIdentificacion))
                throw new Exception("Guarda el número de identificación antes de generar el Anexo XVII.");
            if(string.IsNullOrEmpty(datosAnexoXVII.cDomicilio))
                throw new Exception("Guarda el domicilio antes de generar el Anexo XVII.");
            if (string.IsNullOrEmpty(datosAnexoXVII.cNumero))
                throw new Exception("Guarda el número de la dirección antes de generar el Anexo XVII.");
            if (datosAnexoXVII.iCP == null || string.IsNullOrEmpty(datosAnexoXVII.iCP.ToString()))
                throw new Exception("Guarda el código postal antes de generar el Anexo XVII.");

                string templateName = "ANEXO_XVII.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;

                    DateTime fechaActual = datosAnexoXVII.dFechaSolicitud ?? DateTime.Now;
                    //ReemplazarTextoEnDocumento(body, "{{FOLIO_EXPEDIENTE}}", folioExpediente);

                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoXVII.cDescLocalidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoXVII.cDescMunicipio ?? "", false, true);
                    
                    ReemplazarTextoEnDocumento(body, "{{DIA}}", fechaActual.ToString("dd"), false, true);
                    //Imprimir el mes en letras
                    ReemplazarTextoEnDocumento(body, "{{MES}}", fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX")), false, true);
                    ReemplazarTextoEnDocumento(body, "{{ANIO}}", fechaActual.ToString("yyyy"), false, true);

                    ReemplazarTextoEnDocumento(body, "{{PRODUCTOR}}", datosAnexoXVII.cNombreProductor ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{NUM_IDENTIFICACION}}", datosAnexoXVII.cNumIdentificacion ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{DOMICILIO}}", (datosAnexoXVII.cDomicilio ?? "") + " " + (datosAnexoXVII.cNumero ?? "")  + (datosAnexoXVII.iCP.HasValue ? " CP. " + datosAnexoXVII.iCP.Value.ToString() : ""), false, true);
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", datosAnexoXVII.cDescEntidadFederativa ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{CURP_PRODUCTOR}}", datosAnexoXVII.cCurpProd ?? "", false, true);


                    // Limpieza final de cualquier etiqueta no reemplazada
                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }


        public async Task<byte[]> GenerarAnexoXVIII(int iCveProductor)
        {
            var datosAnexoXVIII = await _repository.ObtieneDatosAnexoXVIII(iCveProductor);
            if (datosAnexoXVIII == null)
                throw new Exception("Datos del Anexo XVIII no encontrados.");

            if(datosAnexoXVIII.dFechaCarta == null)
                throw new Exception("Guarda la fecha de la carta antes de generar el Anexo XVIII.");

            string templateName = "ANEXO_XVIII.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;

                    DateTime fechaActual = datosAnexoXVIII.dFechaCarta ?? DateTime.Now;
                    //ReemplazarTextoEnDocumento(body, "{{FOLIO_EXPEDIENTE}}", folioExpediente);
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", datosAnexoXVIII.cDescEntidadFederativa ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoXVIII.cDescMunicipio ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoXVIII.cDescLocalidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{DIA}}", fechaActual.ToString("dd"), false, true);
                    //Imprimir el mes en letras
                    ReemplazarTextoEnDocumento(body, "{{MES}}", fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX")), false, true);
                    ReemplazarTextoEnDocumento(body, "{{ANIO}}", fechaActual.ToString("yyyy"), false, true);

                    ReemplazarTextoEnDocumento(body, "{{PRODUCTOR}}", datosAnexoXVIII.cNombreProductor ?? "", true, true);
                    ReemplazarTextoEnDocumento(body, "{{PRODUCTOR_FIRMA}}", datosAnexoXVIII.cNombreProductor ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{CURP_PRODUCTOR}}", datosAnexoXVIII.cCurpProd ?? "", false, true);

                    // Limpieza final de cualquier etiqueta no reemplazada
                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        public async Task<byte[]> GenerarAnexoVII(int iCveProductor, int iCveComunidad)
        {
            var datosAnexoVII = await _repository.ObtieneDatosAnexoVII121Pages(iCveComunidad);
            if (datosAnexoVII == null)
                throw new Exception("Datos del Anexo VII no encontrados.");

            string templateName = "ANEXO_VII_CONVENIO_CONCERTACION_MILPATECA.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            using (MemoryStream mem = new MemoryStream())
            {
                await mem.WriteAsync(templateBytes, 0, templateBytes.Length);

                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
                {
                    var body = wordDoc.MainDocumentPart.Document.Body;

                    DateTime fechaActual = DateTime.Now;
                    ReemplazarTextoEnDocumento(body, "{{ID_COMUNIDAD}}", datosAnexoVII.cClaveComunidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{NOMBRE_COMUNIDAD}}", datosAnexoVII.cNombreComunidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{ENTIDAD_FEDERATIVA}}", datosAnexoVII.cDescEntidadFederativa ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{MUNICIPIO}}", datosAnexoVII.cDescMunicipio ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{LOCALIDAD}}", datosAnexoVII.cDescLocalidad ?? "", false, true);
                    ReemplazarTextoEnDocumento(body, "{{DIA}}", fechaActual.ToString("dd"), false, true);
                    //Imprimir el mes en letras
                    ReemplazarTextoEnDocumento(body, "{{MES}}", fechaActual.ToString("MMMM", new System.Globalization.CultureInfo("es-MX")), false, true);
                    ReemplazarTextoEnDocumento(body, "{{ANIO}}", fechaActual.ToString("yyyy"), false, true);
                    ReemplazarTextoEnDocumento(body, "{{TECNICO}}", datosAnexoVII.cNombreTecnico ?? "", false, true);


                    // Limpieza final de cualquier etiqueta no reemplazada
                    LimpiarEtiquetasRestantesEnDocumento(body);

                    wordDoc.MainDocumentPart.Document.Save();
                    wordDoc.Save();
                }

                return mem.ToArray();
            }
        }

        public async Task<bool> TransferirComunidad(REDABI_TransferirComunidadDTO dto)
        {
            return await _repository.TransferirComunidad(dto);
        }
    
        public async Task<REDABI_ElegibilidadTarjetaDTO> ValidarElegibilidadTarjeta(int iCveComunidad)
        {
            return await _repository.ValidarElegibilidadTarjeta(iCveComunidad);
        }

        public async Task<bool> GuardarDatosComiteTitular(REDABI_GuardarComiteTitularDTO modelo)
        {
            return await _repository.GuardarDatosComiteTitular(modelo);
        }

        public async Task<List<REDABI_SembrandoVidaProductorDTO>> ListaSembrandoVida(int iCveComunidad)
        {
            return await _repository.ListaSembrandoVida(iCveComunidad);
        }

        public async Task<bool> DeclararSembrandoVida(int iCveComunidad, int iCveUsuario, List<int> iCveProductoresSembrandoVida)
        {
            return await _repository.DeclararSembrandoVida(iCveComunidad, iCveUsuario, iCveProductoresSembrandoVida);
        }

        public async Task<bool> DeclararSiSembrandoVida(int iCveProductor, int iCveUsuario)
        {
            return await _repository.DeclararSiSembrandoVida(iCveProductor, iCveUsuario);
        }

        public async Task<List<REDABI_SembrandoVida_CartaListaDTO>> ObtenerCartasSembrandoVidaLista(int iCveUsuario)
        {
            return await _repository.ObtenerCartasSembrandoVidaLista(iCveUsuario);
        }

        public async Task<byte[]> GenerarCartasSembrandoVida(int iCveUsuario, List<int> iCveProductores, DateTime dFecha)
        {
            if (iCveProductores == null || iCveProductores.Count == 0)
                throw new InvalidOperationException("Selecciona al menos un productor.");

            var datosProductores = await _repository.ObtenerCartasSembrandoVidaDatos(iCveUsuario, iCveProductores);
            if (datosProductores == null || datosProductores.Count == 0)
                throw new InvalidOperationException("Ninguno de los productores seleccionados está en la lista de Sembrando Vida.");

            string templateName = "CARTA_SEMBRANDO_VIDA.docx";
            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", templateName);
            if (!File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);
            }
            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"No se encontró la plantilla en la ruta: {templatePath}");
            }

            byte[] templateBytes = await File.ReadAllBytesAsync(templatePath);
            string fechaFormateada = dFecha.ToString("d 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-MX"));

            using var memFinal = new MemoryStream();
            await memFinal.WriteAsync(templateBytes, 0, templateBytes.Length);

            using (WordprocessingDocument wordDocFinal = WordprocessingDocument.Open(memFinal, true))
            {
                var bodyFinal = wordDocFinal.MainDocumentPart?.Document.Body;
                if (bodyFinal == null)
                    throw new InvalidOperationException("Plantilla Word inválida.");

                var sectionProps = bodyFinal.Elements<SectionProperties>().FirstOrDefault()?.CloneNode(true) as SectionProperties;
                bodyFinal.RemoveAllChildren();

                bool primerDocumento = true;
                foreach (var prod in datosProductores)
                {
                    if (!primerDocumento)
                    {
                        bodyFinal.AppendChild(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
                    }
                    primerDocumento = false;

                    using var memTemp = new MemoryStream();
                    memTemp.Write(templateBytes, 0, templateBytes.Length);
                    using (WordprocessingDocument wordDocTemp = WordprocessingDocument.Open(memTemp, true))
                    {
                        var bodyTemp = wordDocTemp.MainDocumentPart?.Document.Body;
                        if (bodyTemp != null)
                        {
                            ReemplazarTextoEnDocumento(bodyTemp, "{{LUGAR}}", prod.cLugar ?? "", false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{FECHA}}", fechaFormateada, false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{PRODUCTOR}}", prod.cNombreProductor ?? "", false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{CURP_PRODUCTOR}}", prod.cCURP ?? "", false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{LOCALIDAD}}", prod.cLocalidad ?? "", false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{MUNICIPIO}}", prod.cMunicipio ?? "", false, true);
                            
                            // Normalización de entidad federativa: Si el catálogo ya trae "Estado de", se remueve para evitar "estado de Estado de México"
                            string entidadFederativa = prod.cEntidadFederativa ?? "";
                            if (entidadFederativa.StartsWith("Estado de ", StringComparison.OrdinalIgnoreCase))
                            {
                                entidadFederativa = entidadFederativa.Substring("Estado de ".Length).Trim();
                            }
                            ReemplazarTextoEnDocumento(bodyTemp, "{{ENTIDAD_FEDERATIVA}}", entidadFederativa, false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{COMUNIDAD}}", prod.cNombreComunidad ?? "", false, true);
                            ReemplazarTextoEnDocumento(bodyTemp, "{{ID_COMUNIDAD}}", prod.cClaveComunidad ?? "", false, true);

                            LimpiarEtiquetasRestantesEnDocumento(bodyTemp);

                            foreach (var element in bodyTemp.Elements())
                            {
                                if (element is not SectionProperties)
                                {
                                    bodyFinal.AppendChild(element.CloneNode(true));
                                }
                            }
                        }
                    }
                }

                if (sectionProps != null)
                {
                    bodyFinal.AppendChild(sectionProps);
                }

                wordDocFinal.MainDocumentPart.Document.Save();
                wordDocFinal.Save();
            }

            return memFinal.ToArray();
        }
    }
}