using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;

namespace REDABI.BLL.Servicios
{
    public class FileCompressorService : IFileCompressorService
    {
        public async Task<MemoryStream> CompressFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("El archivo es inválido o está vacío.", nameof(file));

            using var inputStream = file.OpenReadStream();
            return await CompressStreamAsync(inputStream, file.FileName, file.ContentType);
        }

        public async Task<MemoryStream> CompressStreamAsync(Stream inputStream, string fileName, string contentType)
        {
            var outputStream = new MemoryStream();
            string extension = Path.GetExtension(fileName)?.ToLower() ?? "";

            bool isImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".webp" || 
                           (contentType != null && contentType.StartsWith("image/"));

            bool isPdf = extension == ".pdf" || contentType == "application/pdf";

            if (isImage)
            {
                await CompressImageAsync(inputStream, outputStream);
            }
            else if (isPdf)
            {
                await CompressPdfAsync(inputStream, outputStream);
            }
            else
            {
                await inputStream.CopyToAsync(outputStream);
            }

            outputStream.Position = 0;
            return outputStream;
        }

        private async Task CompressImageAsync(Stream inputStream, MemoryStream outputStream)
        {
            try
            {
                using var image = await Image.LoadAsync(inputStream);
                
                int maxWidth = 1920;
                int maxHeight = 1080;

                if (image.Width > maxWidth || image.Height > maxHeight)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(maxWidth, maxHeight),
                        Mode = ResizeMode.Max
                    }));
                }

                var encoder = new JpegEncoder
                {
                    Quality = 75
                };

                await image.SaveAsJpegAsync(outputStream, encoder);
            }
            catch
            {
                inputStream.Position = 0;
                await inputStream.CopyToAsync(outputStream);
            }
        }

        private async Task CompressPdfAsync(Stream inputStream, MemoryStream outputStream)
        {
            try
            {
                using var tempInput = new MemoryStream();
                await inputStream.CopyToAsync(tempInput);
                tempInput.Position = 0;

                using var pdfDocument = PdfReader.Open(tempInput, PdfDocumentOpenMode.Modify);
                pdfDocument.Options.CompressContentStreams = true;
                pdfDocument.Options.NoCompression = false;
                pdfDocument.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;

                pdfDocument.Save(outputStream, false);
            }
            catch
            {
                inputStream.Position = 0;
                await inputStream.CopyToAsync(outputStream);
            }
        }
    }
}
