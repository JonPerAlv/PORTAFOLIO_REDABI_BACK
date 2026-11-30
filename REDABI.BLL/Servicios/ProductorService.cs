using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Word = DocumentFormat.OpenXml.Wordprocessing;
using ExcelToPdf = Spire.Xls;

namespace REDABI.BLL.Servicios
{
    public class ProductorService : IProductorService
    {
        private readonly IProductorRepository _repository;
        private readonly IREDABI_Repository _iREDABI_Repository;

        public ProductorService(IProductorRepository repository, IREDABI_Repository iREDABI_Repository)
        {
            _repository = repository;
            _iREDABI_Repository = iREDABI_Repository;
        }

        public async Task<List<REDABI_ProductorDTO>> Lista(int? iCveTecnico = null, int? iCveComunidad = null, bool bActivo = true)
        {
            return await _repository.Lista(iCveTecnico, iCveComunidad, bActivo);
        }

        public async Task<REDABI_ProductorDTO> Crear(REDABI_ProductorDTO modelo)
        {
            string advertencia;
            REDABI.Utility.Validaciones.ValidarCURPCompleta(modelo.cCURP, out advertencia);

            try
            {
                modelo.dFechaRegistro = DateTime.Now;
                modelo.bActivo = true;
                var id = await _repository.GuardarProductor(modelo);
                modelo.iCveProductor = id;
                return modelo;
            }
            catch (Exception ex) when (ex.Message.Contains("UQ_Productores_CURP") || (ex.InnerException != null && ex.InnerException.Message.Contains("UQ_Productores_CURP")))
            {
                throw new Exception("Ya existe un productor registrado con la misma CURP.");
            }
        }

        public async Task<bool> Editar(REDABI_ProductorDTO modelo)
        {
            string advertencia;
            REDABI.Utility.Validaciones.ValidarCURPCompleta(modelo.cCURP, out advertencia);

            try
            {
                var id = await _repository.GuardarProductor(modelo);
                return id > 0;
            }
            catch (Exception ex) when (ex.Message.Contains("UQ_Productores_CURP") || (ex.InnerException != null && ex.InnerException.Message.Contains("UQ_Productores_CURP")))
            {
                throw new Exception("Ya existe un productor registrado con la misma CURP.");
            }
        }

        public async Task<bool> Eliminar(int iCveProductor, int iCveUsuarioBaja, string? cMotivo = null)
        {
            return await _repository.EliminarProductor(iCveProductor, iCveUsuarioBaja, cMotivo);
        }

        public async Task<bool> Reincorporar(int iCveProductor, int iCveUsuario, string cMotivo)
        {
            return await _repository.ReincorporarProductor(iCveProductor, iCveUsuario, cMotivo);
        }

        public async Task<bool> MigrarProductores(int iCveTecnicoOrigen, int iCveTecnicoDestino, int iCveUsuario, string motivo)
        {
            return await _repository.MigrarProductores(iCveTecnicoOrigen, iCveTecnicoDestino, iCveUsuario, motivo);
        }

        public async Task<List<REDABI_PeriodosCapturaDTO>> ListaPeriodos()
        {
            return await _repository.ListaPeriodos();
        }

        public async Task<bool> GestionarPeriodo(REDABI_PeriodosCapturaDTO modelo)
        {
            return await _repository.GestionarPeriodo(modelo);
        }

        public async Task<bool> EsPeriodoCapturaValido()
        {
            return await _repository.EsPeriodoCapturaValido();
        }

        public async Task<int> ObtenerConteoProductoresPorTecnico(int iCveTecnico)
        {
            return await _repository.ObtenerConteoProductoresPorTecnico(iCveTecnico);
        }

        public async Task<int> AsignarFolioAnexo(int iCveProductor)
        {
            return await _repository.AsignarFolioAnexo(iCveProductor);
        }

        public async Task<REDABI_ProductorDTO?> ObtenerPorId(int iCveProductor)
        {
            return await _repository.ObtenerPorId(iCveProductor);
        }

        public async Task<bool> MarcarExpedienteCompleto(int iCveProductor, bool bCompleto)
        {
            return await _repository.MarcarExpedienteCompleto(iCveProductor, bCompleto);
        }

        public async Task<byte[]> GenerarAnexoWord(int iCveProductor)
        {
            var prod = await _repository.ObtenerPorId(iCveProductor);
            if (prod == null)
                throw new Exception("Productor no encontrado.");

            using (MemoryStream mem = new MemoryStream())
            {
                using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(mem, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                    mainPart.Document = new Word.Document();
                    Word.Body body = mainPart.Document.AppendChild(new Word.Body());

                    // Title Paragraph
                    Word.Paragraph titlePara = body.AppendChild(new Word.Paragraph());
                    Word.ParagraphProperties titleProperties = new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Center });
                    titlePara.AppendChild(titleProperties);
                    Word.Run titleRun = titlePara.AppendChild(new Word.Run());
                    Word.RunProperties titleRunProperties = new Word.RunProperties(new Word.Bold(), new Word.FontSize() { Val = "32" });
                    titleRun.AppendChild(titleRunProperties);
                    titleRun.AppendChild(new Text("ANEXO DE EXPEDIENTE DIGITAL - REDABI"));

                    // Spacer
                    body.AppendChild(new Word.Paragraph());

                    // Folio Paragraph
                    Word.Paragraph folioPara = body.AppendChild(new Word.Paragraph());
                    Word.ParagraphProperties folioProperties = new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Right });
                    folioPara.AppendChild(folioProperties);
                    Run folioRun = folioPara.AppendChild(new Run());
                    RunProperties folioRunProperties = new RunProperties(new Bold(), new Word.FontSize() { Val = "24" });
                    folioRun.AppendChild(folioRunProperties);
                    string folioStr = prod.iFolioAnexo.HasValue ? prod.iFolioAnexo.Value.ToString("D7") : "S/F";
                    folioRun.AppendChild(new Text($"FOLIO: {folioStr}"));

                    // Spacer
                    body.AppendChild(new Word.Paragraph());

                    // Producer Info Header
                    Word.Paragraph headerPara = body.AppendChild(new Word.Paragraph());
                    Run headerRun = headerPara.AppendChild(new Run());
                    headerRun.AppendChild(new RunProperties(new Word.Bold(), new Word.FontSize() { Val = "22" }));
                    headerRun.AppendChild(new Text("DATOS GENERALES DEL PRODUCTOR"));
                    
                    // Table for Data
                    Table table = body.AppendChild(new Table());
                    Word.TableProperties tblProp = new Word.TableProperties(
                        new Word.TableBorders(
                            new Word.TopBorder() { Val = Word.BorderValues.Single, Size = 4 },
                            new Word.BottomBorder() { Val = Word.BorderValues.Single, Size = 4 },
                            new Word.LeftBorder() { Val = Word.BorderValues.Single, Size = 4 },
                            new Word.RightBorder() { Val = Word.BorderValues.Single, Size = 4 },
                            new Word.InsideHorizontalBorder() { Val = Word.BorderValues.Single, Size = 4 },
                            new Word.InsideVerticalBorder() { Val = Word.BorderValues.Single, Size = 4 }
                        )
                    );
                    table.AppendChild(tblProp);

                    AddTableRow(table, "Nombre Completo:", $"{prod.cNombre} {prod.cPrimerApellido} {prod.cSegundoApellido}".Trim());
                    AddTableRow(table, "CURP:", prod.cCURP ?? "");
                    AddTableRow(table, "Comunidad / Localidad:", prod.cLocalidadDesc ?? prod.cLocalidad ?? "");
                    AddTableRow(table, "Municipio:", prod.cMunicipio ?? "");
                    AddTableRow(table, "Teléfono Móvil:", prod.cTelefonoMovil ?? "");
                    AddTableRow(table, "Email:", prod.cEmail ?? "No registrado");
                    AddTableRow(table, "Fecha de Ingreso:", prod.dFechaIngreso != default ? prod.dFechaIngreso.ToString("dd/MM/yyyy") : "");

                    // Spacer
                    body.AppendChild(new Word.Paragraph());
                    body.AppendChild(new Word.Paragraph());

                    // Declaration Text
                    Word.Paragraph declPara = body.AppendChild(new Word.Paragraph());
                    Run declRun = declPara.AppendChild(new Run());
                    declRun.AppendChild(new RunProperties(new Word.FontSize() { Val = "22" }));
                    declRun.AppendChild(new Text("Por medio del presente anexo, se hace constar que el expediente digital del productor arriba mencionado cuenta con la documentación requerida cargada y validada en la plataforma Google Drive de REDABI."));

                    // Spacer
                    body.AppendChild(new Word.Paragraph());
                    body.AppendChild(new Word.Paragraph());
                    body.AppendChild(new Word.Paragraph());

                    // Signature block
                    Table sigTable = body.AppendChild(new Table());
                    Word.TableProperties sigTableProp = new Word.TableProperties(new Word.TableBorders(
                        new Word.TopBorder() { Val = Word.BorderValues.None },
                        new Word.BottomBorder() { Val = Word.BorderValues.None },
                        new Word.LeftBorder() { Val = Word.BorderValues.None },
                        new Word.RightBorder() { Val = Word.BorderValues.None }
                    ));
                    sigTable.AppendChild(sigTableProp);

                    Word.TableRow sigRow = sigTable.AppendChild(new Word.TableRow());
                    Word.TableCell cell1 = sigRow.AppendChild(new Word.TableCell());
                    Word.Paragraph p1Line = cell1.AppendChild(new Word.Paragraph());
                    p1Line.AppendChild(new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Center }));
                    p1Line.AppendChild(new Run(new Text("_____________________________")));
                    Word.Paragraph p1Text = cell1.AppendChild(new Word.Paragraph());
                    p1Text.AppendChild(new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Center }));
                    p1Text.AppendChild(new Run(new Text("Firma del Productor")));

                    Word.TableCell cell2 = sigRow.AppendChild(new Word.TableCell());
                    Word.Paragraph p2Line = cell2.AppendChild(new Word.Paragraph());
                    p2Line.AppendChild(new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Center }));
                    p2Line.AppendChild(new Run(new Text("_____________________________")));
                    Word.Paragraph p2Text = cell2.AppendChild(new Word.Paragraph());
                    p2Text.AppendChild(new Word.ParagraphProperties(new Word.Justification() { Val = Word.JustificationValues.Center }));
                    p2Text.AppendChild(new Run(new Text("Firma del Técnico")));

                    mainPart.Document.Save();
                    wordDocument.Save();
                }

                return mem.ToArray();
            }
        }

        private void AddTableRow(Table table, string label, string value)
        {
            Word.TableRow row = table.AppendChild(new Word.TableRow());

            Word.TableCell labelCell = row.AppendChild(new Word.TableCell());
            Word.Paragraph labelP = labelCell.AppendChild(new Word.Paragraph());
            Run labelRun = labelP.AppendChild(new Run());
            labelRun.AppendChild(new RunProperties(new Bold()));
            labelRun.AppendChild(new Text(label));

            Word.TableCell valueCell = row.AppendChild(new Word.TableCell());
            Word.Paragraph valueP = valueCell.AppendChild(new Word.Paragraph());
            valueP.AppendChild(new Run(new Text(value)));
        }

        private bool ValidarCURP(string curp)
        {
            if (string.IsNullOrEmpty(curp)) return false;
            string regex = @"^[A-Z][AEIOUX][A-Z]{2}\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[HM](AS|BC|BS|CC|CH|CL|CM|CS|DF|DG|GR|GT|HG|JC|MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z0-9]\d$";
            return Regex.IsMatch(curp.ToUpper(), regex);
        }

        public async Task<byte[]> GenerarAnexoExcel(int iCveProductor)
        {
            // 1. Obtener los datos del productor utilizando la misma lógica de tu repositorio
            var prod = await _repository.ObtenerPorId(iCveProductor);
            if (prod == null)
                throw new Exception("Productor no encontrado.");

            // 2. Definir la ruta del template. 
            // Directory.GetCurrentDirectory() apunta a la raíz del proyecto API REST.
            string templateName = "TemplateProductor.xlsx";
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Template", templateName);

            if (!File.Exists(templatePath))
                throw new FileNotFoundException($"No se encontró el template de Excel en la ruta: {templatePath}");

            using (MemoryStream ms = new MemoryStream())
            {
                // 3. Abrir el documento Excel desde la ruta física
                using (var workbook = new XLWorkbook(templatePath))
                {
                    // 4. Seleccionar la hoja de trabajo (por índice 1 o por el nombre de la pestaña)
                    var worksheet = workbook.Worksheet(1); // También puede ser workbook.Worksheet("NombreHoja")

                    // 5. Insertar los valores en las celdas específicas
                    string folioStr = prod.iFolioAnexo.HasValue ? prod.iFolioAnexo.Value.ToString("D7") : "S/F";

                    // Ejemplo de asignación de celdas (Ajusta "C4", "C5", etc., según tu template real)
                    worksheet.Cell("C3").Value = $"FOLIO: {folioStr}";
                    worksheet.Cell("C5").Value = $"{prod.cNombre} {prod.cPrimerApellido} {prod.cSegundoApellido}".Trim();
                    worksheet.Cell("C6").Value = prod.cCURP ?? "";
                    worksheet.Cell("C7").Value = prod.cLocalidadDesc ?? prod.cLocalidad ?? "";
                    worksheet.Cell("C8").Value = prod.cMunicipio ?? "";
                    worksheet.Cell("C9").Value = prod.cTelefonoMovil ?? "";
                    worksheet.Cell("C10").Value = prod.cEmail ?? "No registrado";

                    if (prod.dFechaIngreso != default)
                    {
                        worksheet.Cell("C11").Value = prod.dFechaIngreso.ToString("dd/MM/yyyy");
                    }

                    // 6. Guardar los cambios directamente en el MemoryStream
                    workbook.SaveAs(ms);
                }

                // 7. Retornar el archivo como arreglo de bytes para que el controlador lo descargue
                return ms.ToArray();
            }
        }

        public async Task<byte[]> GenerarConstanciaPdf(int iCveProductor)
        {
            // 1. Obtener datos desde el repositorio
            var prod = await _repository.ObtenerPorId(iCveProductor);            
            if (prod == null)
                throw new Exception("Productor no encontrado.");
            var tecnico = prod.iCveTecnico > 0 ? await _iREDABI_Repository.Leer_V_DatosTecnico(prod.iCveTecnico) : null;

            // 2. Definir la ruta del template en la raíz de la API REST
            string templateName = "CONSTANCIA_REGISTRO_PRODUCTOR.xlsx";
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", templateName);

            if (!File.Exists(templatePath))
                throw new FileNotFoundException($"No se encontró el template en: {templatePath}");

            // 3. Cargar el libro de Excel con Spire.XLS
            ExcelToPdf.Workbook workbook = new ExcelToPdf.Workbook();
            workbook.LoadFromFile(templatePath);

            // 4. Seleccionar la primera hoja, que contiene el "FORMATO"
            ExcelToPdf.Worksheet sheet = workbook.Worksheets[0]; // También puedes usar workbook.Worksheets["FORMATO"]

            // 1.5. Si no tiene folio asignado, autogenerarlo automáticamente
            if (!prod.iFolioAnexo.HasValue || prod.iFolioAnexo.Value == 0)
            {
                try
                {
                    prod.iFolioAnexo = await _repository.AsignarFolioAnexo(iCveProductor);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error en la creacion del folio: {ex.Message}");
                }
            }

            // 5. Inyectar los valores en las celdas
            string folioStr = prod.iFolioAnexo.HasValue ? prod.iFolioAnexo.Value.ToString("D7") : "S/F";

            // Asignación de Folio
            sheet.Range["Z1"].Text = folioStr;

            // Asignación de Datos Generales
            sheet.Range["F9"].Text = $"{prod.cNombre} {prod.cPrimerApellido} {prod.cSegundoApellido}".Trim();
            sheet.Range["F11"].Text = prod.cCURP ?? "";
            sheet.Range["H20"].Text = tecnico != null ? $"{tecnico.cNombre} {tecnico.cPrimerApellido} {tecnico.cSegundoApellido}".Trim() : "";
            sheet.Range["H22"].Text = "TÉCNICO TERRITORIAL";
            sheet.Range["H28"].Text = $"{prod.cNombre} {prod.cPrimerApellido} {prod.cSegundoApellido}".Trim();

            // Asignación de Fecha separada según el formato (Día, Mes, Año)
            if (prod.dFechaIngreso != default)
            {                
                sheet.Range["Z2"].Text = prod.dFechaIngreso.ToString("dd") + "  " +  prod.dFechaIngreso.ToString("MM")  + "  " + prod.dFechaIngreso.ToString("yyyy");                
            }

            // 6. Configurar la hoja para evitar cortes extraños en el PDF
            sheet.PageSetup.FitToPagesWide = 1;
            sheet.PageSetup.FitToPagesTall = 1; // Fuerza a que todo el formato encaje en una sola página de alto

            // 7. Renderizar a PDF directamente en memoria
            using (MemoryStream ms = new MemoryStream())
            {
                // Guardamos el documento especificando el formato de salida como PDF
                workbook.SaveToStream(ms, ExcelToPdf.FileFormat.PDF);

                return ms.ToArray();
            }
        }

        
    }
}
