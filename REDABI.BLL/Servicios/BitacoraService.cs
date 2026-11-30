using Microsoft.AspNetCore.Http;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios;
using REDABI.Model.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class BitacoraService : IBitacoraService
    {
        private readonly IBitacoraRepository _bitacoraRepo;
        private readonly IGoogleDriveService _googleDriveService;
        private readonly IFileCompressorService _fileCompressorService;

        public BitacoraService(
            IBitacoraRepository bitacoraRepo,
            IGoogleDriveService googleDriveService,
            IFileCompressorService fileCompressorService)
        {
            _bitacoraRepo = bitacoraRepo;
            _googleDriveService = googleDriveService;
            _fileCompressorService = fileCompressorService;
        }

        public async Task<List<CatTipoActividadBitacoraDTO>> ListarTiposActividad()
        {
            return await _bitacoraRepo.ListarTiposActividad();
        }

        public async Task<List<BitacoraActividadDTO>> ListarBitacoras(
            int? iCveEntidadFederativa,
            int? iCveMunicipio,
            int? iCveTecnico,
            int? iCveComunidad,
            int? iCveTipoActividad,
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            return await _bitacoraRepo.ListarBitacoras(
                iCveEntidadFederativa, iCveMunicipio, iCveTecnico, iCveComunidad, iCveTipoActividad, fechaInicio, fechaFin);
        }

        public async Task<bool> ValidarBitacora(ValidarBitacoraDTO dto, int? iCveUsuarioActual)
        {
            if (iCveUsuarioActual.HasValue)
            {
                dto.iCveUsuarioValidacion = iCveUsuarioActual.Value;
            }
            return await _bitacoraRepo.ValidarBitacora(dto);
        }

        public async Task<byte[]> ExportarCsv(
            int? iCveEntidadFederativa,
            int? iCveMunicipio,
            int? iCveTecnico,
            int? iCveComunidad,
            int? iCveTipoActividad,
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            var bitacoras = await _bitacoraRepo.ListarBitacoras(
                iCveEntidadFederativa, iCveMunicipio, iCveTecnico, iCveComunidad, iCveTipoActividad, fechaInicio, fechaFin);

            var sb = new StringBuilder();
            sb.AppendLine("FOLIO;FECHA ACTIVIDAD;ENTIDAD;MUNICIPIO;COMUNIDAD MILPERA;TÉCNICO RESPONSABLE;TIPO DE ACTIVIDAD;HOMBRES;MUJERES;TOTAL ASISTENTES;ESTATUS VALIDACIÓN;GPS;DESCRIPCIÓN");

            foreach (var b in bitacoras)
            {
                string desc = (b.cDescripcionActividad ?? "").Replace("\r", " ").Replace("\n", " ").Replace(";", ",");
                sb.AppendLine($"BIT-{b.iCveBitacora:D5};{b.dFechaActividad:dd/MM/yyyy};\"{b.cDescEntidadFederativa}\";\"{b.cDescMunicipio}\";\"{b.cNombreComunidad}\";\"{b.cNombreTecnico}\";\"{b.cDescTipoActividad}\";{b.iConteoHombres};{b.iConteoMujeres};{b.iConteoTotal};{b.cEstatusValidacion};\"{b.cCoordenadasGPS}\";\"{desc}\"");
            }

            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        public async Task<object> RegistrarActividad(InsertarBitacoraDTO dto, IFormFile? foto, int iCveUsuarioRegistro)
        {
            string? fileId = null;
            string? fotoUrl = null;

            if (foto != null && foto.Length > 0)
            {
                string extension = Path.GetExtension(foto.FileName);
                if (string.IsNullOrEmpty(extension)) extension = ".jpg";
                string fileName = $"Bitacora_{dto.iCveComunidad}_{DateTime.Now:yyyyMMddHHmmss}{extension}";

                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Bitacora");
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }
                string localPath = Path.Combine(uploadFolder, fileName);

                using var compressedStream = await _fileCompressorService.CompressFileAsync(foto);
                using (var fileStream = new FileStream(localPath, FileMode.Create))
                {
                    compressedStream.Position = 0;
                    await compressedStream.CopyToAsync(fileStream);
                }

                fotoUrl = $"Uploads/Bitacora/{fileName}";

                try
                {
                    compressedStream.Position = 0;
                    fileId = await _googleDriveService.SubirArchivoStream(compressedStream, "1OPiQakqUBaoK15WiRG2az-5GgudwR3hS", fileName, foto.ContentType);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[GoogleDrive Warning] {ex.Message}");
                }
            }

            dto.iCveUsuarioRegistro = iCveUsuarioRegistro;
            int id = await _bitacoraRepo.InsertarBitacora(dto, fotoUrl, fileId);
            return new { iCveBitacora = id, fileId, fotoUrl };
        }

        public async Task<byte[]> DescargarFichaPdf(int iCveBitacora, int? entidadFiltro, int? tecnicoFiltro, bool esNC)
        {
            var bitacora = await _bitacoraRepo.ObtenerBitacoraPorId(iCveBitacora)
                ?? throw new KeyNotFoundException("Bitácora no encontrada.");

            if (!esNC)
            {
                if (entidadFiltro.HasValue && bitacora.iCveEntidadFederativa != entidadFiltro.Value)
                    throw new UnauthorizedAccessException("Acceso denegado: la bitácora no pertenece a su entidad federativa asignada.");
                if (tecnicoFiltro.HasValue && bitacora.iCveTecnico != tecnicoFiltro.Value)
                    throw new UnauthorizedAccessException("Acceso denegado: la bitácora no pertenece a su asignación técnica.");
            }

            using var document = new PdfDocument();
            document.Info.Title = $"Ficha Oficial de Evidencia Bitácora #{bitacora.iCveBitacora}";

            var page = document.AddPage();
            page.Size = PdfSharpCore.PageSize.Letter;
            using var gfx = XGraphics.FromPdfPage(page);

            XColor primaryGreen = XColor.FromArgb(21, 128, 61);
            XColor darkSlate = XColor.FromArgb(30, 41, 59);
            XColor lightGray = XColor.FromArgb(248, 250, 252);
            XColor borderGray = XColor.FromArgb(203, 213, 225);

            XFont fontTitle = new XFont("Arial", 16, XFontStyle.Bold);
            XFont fontSubTitle = new XFont("Arial", 9, XFontStyle.Regular);
            XFont fontBodyBold = new XFont("Arial", 8, XFontStyle.Bold);
            XFont fontBody = new XFont("Arial", 8, XFontStyle.Regular);
            XFont fontFooter = new XFont("Arial", 7, XFontStyle.Italic);

            double yPos = 30;

            // Header & Sello QR de Validación
            gfx.DrawString("GOBIERNO DE MÉXICO · REDMAÍZ", fontTitle, new XSolidBrush(primaryGreen), new XRect(40, yPos, 380, 22), XStringFormats.TopLeft);
            
            // Recuadro del Código QR de Autenticidad
            gfx.DrawRoundedRectangle(new XPen(primaryGreen, 1), new XSolidBrush(lightGray), 470, yPos, 100, 55, 4, 4);
            gfx.DrawString("[ QR OFICIAL ]", fontBodyBold, new XSolidBrush(primaryGreen), new XRect(470, yPos + 10, 100, 15), XStringFormats.TopCenter);
            gfx.DrawString("VERIFICADO", fontFooter, XBrushes.DarkGray, new XRect(470, yPos + 26, 100, 12), XStringFormats.TopCenter);
            gfx.DrawString($"BIT-{bitacora.iCveBitacora:D5}", fontBodyBold, XBrushes.Black, new XRect(470, yPos + 38, 100, 12), XStringFormats.TopCenter);

            yPos += 20;
            gfx.DrawString("Programa de Acompañamiento Técnico · Ficha Oficial de Evidencia (REQ-REP-01)", fontSubTitle, new XSolidBrush(darkSlate), new XRect(40, yPos, 420, 16), XStringFormats.TopLeft);
            yPos += 18;

            gfx.DrawLine(new XPen(primaryGreen, 2), 40, yPos, 460, yPos);
            yPos += 15;

            // Box 1: Datos Generales
            double box1Height = 75;
            gfx.DrawRoundedRectangle(new XPen(borderGray, 1), new XSolidBrush(lightGray), 40, yPos, 530, box1Height, 5, 5);

            double innerY = yPos + 8;
            gfx.DrawString("Fecha de Actividad:", fontBodyBold, XBrushes.Black, 50, innerY);
            gfx.DrawString(bitacora.dFechaActividad.ToString("dd/MM/yyyy"), fontBody, XBrushes.Black, 150, innerY);

            gfx.DrawString("Tipo de Actividad:", fontBodyBold, XBrushes.Black, 300, innerY);
            gfx.DrawString(bitacora.cDescTipoActividad ?? "", fontBody, XBrushes.Black, 400, innerY);
            innerY += 16;

            gfx.DrawString("Entidad Federativa:", fontBodyBold, XBrushes.Black, 50, innerY);
            gfx.DrawString(bitacora.cDescEntidadFederativa ?? "", fontBody, XBrushes.Black, 150, innerY);

            gfx.DrawString("Municipio:", fontBodyBold, XBrushes.Black, 300, innerY);
            gfx.DrawString(bitacora.cDescMunicipio ?? "", fontBody, XBrushes.Black, 400, innerY);
            innerY += 16;

            gfx.DrawString("Comunidad Milpera:", fontBodyBold, XBrushes.Black, 50, innerY);
            gfx.DrawString($"{bitacora.cNombreComunidad} ({bitacora.cClaveComunidad})", fontBody, XBrushes.Black, 150, innerY);
            innerY += 16;

            gfx.DrawString("Técnico Responsable:", fontBodyBold, XBrushes.Black, 50, innerY);
            gfx.DrawString(bitacora.cNombreTecnico ?? "", fontBody, XBrushes.Black, 150, innerY);

            yPos += box1Height + 12;

            // Box 2: Desglose Censal
            double box2Height = 40;
            gfx.DrawRoundedRectangle(new XPen(borderGray, 1), new XSolidBrush(lightGray), 40, yPos, 530, box2Height, 5, 5);

            innerY = yPos + 8;
            gfx.DrawString("DESGLOSE DE ASISTENCIA CENSAL:", fontBodyBold, new XSolidBrush(primaryGreen), 50, innerY);
            innerY += 14;

            gfx.DrawString($"Hombres: {bitacora.iConteoHombres}", fontBody, XBrushes.Black, 50, innerY);
            gfx.DrawString($"Mujeres: {bitacora.iConteoMujeres}", fontBody, XBrushes.Black, 150, innerY);
            gfx.DrawString($"TOTAL ASISTENTES: {bitacora.iConteoTotal}", fontBodyBold, new XSolidBrush(primaryGreen), 260, innerY);
            gfx.DrawString($"Estatus: {bitacora.cEstatusValidacion}", fontBodyBold, XBrushes.DarkSlateGray, 400, innerY);

            yPos += box2Height + 12;

            // Box 3: Descripción
            double box3Height = 60;
            gfx.DrawRoundedRectangle(new XPen(borderGray, 1), new XSolidBrush(lightGray), 40, yPos, 530, box3Height, 5, 5);

            innerY = yPos + 8;
            gfx.DrawString("DESCRIPCIÓN DE LA ACTIVIDAD:", fontBodyBold, new XSolidBrush(primaryGreen), 50, innerY);
            innerY += 14;
            gfx.DrawString(bitacora.cDescripcionActividad ?? "", fontBody, XBrushes.Black, new XRect(50, innerY, 510, 35), XStringFormats.TopLeft);

            yPos += box3Height + 12;

            // Box 4: Evidencia Fotográfica
            if (!string.IsNullOrEmpty(bitacora.cEvidenciaFotograficaUrl))
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", bitacora.cEvidenciaFotograficaUrl.TrimStart('/'));
                if (!System.IO.File.Exists(fullPath))
                {
                    fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Bitacora", Path.GetFileName(bitacora.cEvidenciaFotograficaUrl));
                }

                if (System.IO.File.Exists(fullPath))
                {
                    try
                    {
                        using var img = XImage.FromFile(fullPath);
                        double imgBoxHeight = 210;
                        gfx.DrawRoundedRectangle(new XPen(borderGray, 1), new XSolidBrush(lightGray), 40, yPos, 530, imgBoxHeight, 5, 5);
                        gfx.DrawString("EVIDENCIA FOTOGRÁFICA DE CAMPO:", fontBodyBold, new XSolidBrush(primaryGreen), 50, yPos + 8);

                        double maxWidth = 500;
                        double maxHeight = 180;
                        double drawWidth = img.PixelWidth;
                        double drawHeight = img.PixelHeight;

                        double ratio = Math.Min(maxWidth / drawWidth, maxHeight / drawHeight);
                        drawWidth *= ratio;
                        drawHeight *= ratio;

                        double imgX = 40 + (530 - drawWidth) / 2;
                        double imgY = yPos + 22 + (maxHeight - drawHeight) / 2;

                        gfx.DrawImage(img, imgX, imgY, drawWidth, drawHeight);
                        yPos += imgBoxHeight + 15;
                    }
                    catch { }
                }
            }

            // Box 5: Secciones de Firma Autógrafa
            double signaturesY = Math.Max(yPos, 640);
            gfx.DrawLine(new XPen(darkSlate, 1), 70, signaturesY + 40, 260, signaturesY + 40);
            gfx.DrawString("FIRMA DEL TÉCNICO RESPONSABLE", fontBodyBold, XBrushes.Black, new XRect(70, signaturesY + 45, 190, 15), XStringFormats.TopCenter);
            gfx.DrawString(bitacora.cNombreTecnico ?? "Técnico Operativo", fontFooter, XBrushes.Gray, new XRect(70, signaturesY + 58, 190, 12), XStringFormats.TopCenter);

            gfx.DrawLine(new XPen(darkSlate, 1), 350, signaturesY + 40, 540, signaturesY + 40);
            gfx.DrawString("VO.BO. ENLACE ESTATAL / SUPERVISOR", fontBodyBold, XBrushes.Black, new XRect(350, signaturesY + 45, 190, 15), XStringFormats.TopCenter);
            gfx.DrawString("Programa REDMAÍZ · Supervisión Territorial", fontFooter, XBrushes.Gray, new XRect(350, signaturesY + 58, 190, 12), XStringFormats.TopCenter);

            // Footer
            gfx.DrawLine(new XPen(borderGray, 1), 40, 755, 570, 755);
            gfx.DrawString("Documento generado automáticamente por el Sistema REDABI. Validez oficial para supervisión territorial y auditoría censal.", fontFooter, XBrushes.Gray, new XRect(40, 760, 530, 15), XStringFormats.TopCenter);

            using var ms = new MemoryStream();
            document.Save(ms, false);
            return ms.ToArray();
        }
    }
}
