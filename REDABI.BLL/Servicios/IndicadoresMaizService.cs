using Microsoft.AspNetCore.Http;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class IndicadoresMaizService : IIndicadoresMaizService
    {
        private const long MaxFotoBytes = 10L * 1024L * 1024L; // 10 MB (#138)
        private const string DriveParentFolderId = "0AD9_56aRffD7Uk9PVA";

        private readonly IIndicadoresMaizRepository _repo;
        private readonly IGoogleDriveService _googleDriveService;

        public IndicadoresMaizService(IIndicadoresMaizRepository repo, IGoogleDriveService googleDriveService)
        {
            _repo = repo;
            _googleDriveService = googleDriveService;
        }

        public Task<IMCatalogosDTO> ObtenerCatalogos(bool bSoloActivos = true)
        {
            return _repo.ObtenerCatalogos(bSoloActivos);
        }

        public Task<List<IMModuloDTO>> ListarModulos(int iCveUsuario, int? iCveCiclo = null)
        {
            return _repo.ListarModulos(iCveUsuario, iCveCiclo);
        }

        public async Task<IMInstrumentoDTO> ObtenerInstrumento(int iCveParcela, int? iCveCiclo, int iCveUsuario)
        {
            if (!await _repo.PuedeConsultarParcela(iCveUsuario, iCveParcela))
                throw new UnauthorizedAccessException("No tiene permiso para consultar este instrumento.");

            return await _repo.ObtenerInstrumento(iCveParcela, iCveCiclo, iCveUsuario);
        }

        public Task<bool> GuardarInstrumento(int iCveInstrumento, int iCveUsuario, IMInstrumentoDTO dto)
        {
            return _repo.GuardarInstrumento(iCveInstrumento, iCveUsuario, dto);
        }

        public Task<bool> FinalizarInstrumento(int iCveInstrumento, int iCveUsuario)
        {
            return _repo.FinalizarInstrumento(iCveInstrumento, iCveUsuario);
        }

        public Task<bool> ReabrirInstrumento(int iCveInstrumento, int iCveUsuario)
        {
            return _repo.ReabrirInstrumento(iCveInstrumento, iCveUsuario);
        }

        public async Task<IMFotoDTO> SubirFoto(int iCveInstrumento, int iCveUsuario, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("Seleccione una fotografía válida.");

            if (file.Length > MaxFotoBytes)
                throw new InvalidOperationException("La fotografía excede el límite permitido de 10 MB.");

            // Validar formato por firma de bytes (JPEG, PNG o HEIC/HEIF), no por extensión (#138)
            var header = new byte[16];
            using (var stream = file.OpenReadStream())
            {
                int read = await stream.ReadAsync(header, 0, header.Length);
                if (read < 12)
                    throw new InvalidOperationException("El archivo no es una imagen válida.");
            }

            var (esValida, ext, contentType) = DetectarFormatoPorFirma(header);
            if (!esValida)
                throw new InvalidOperationException("Solo se aceptan fotografías en formato JPEG, PNG o HEIC.");

            var ctx = await _repo.ObtenerContextoFoto(iCveInstrumento);
            if (ctx == null)
                throw new InvalidOperationException("Instrumento no encontrado.");

            if (!ctx.bCicloVigente || ctx.bFinalizado)
                throw new InvalidOperationException("Solo se puede subir o cambiar la foto cuando el instrumento está En captura en el ciclo vigente.");

            if (!await _repo.EsTecnicoDueno(iCveUsuario, ctx.iCveTecnico))
                throw new InvalidOperationException("Solo el técnico dueño puede subir la foto de mazorcas.");

            if (_googleDriveService == null)
                throw new InvalidOperationException("El servicio de Google Drive no está disponible.");

            string cicloSeguro = SanitizarNombre(ctx.cCiclo);
            string entidadSegura = SanitizarNombre(ctx.cEntidad);
            string claveSegura = SanitizarNombre(string.IsNullOrWhiteSpace(ctx.cClaveMAIC) ? $"INST_{iCveInstrumento}" : ctx.cClaveMAIC);

            string folderId = await _googleDriveService.ObtenerOCrearRutaCarpetas(
                DriveParentFolderId,
                "Indicadores_Maiz",
                cicloSeguro,
                entidadSegura);

            string fileName = $"{claveSegura}_{cicloSeguro}{ext}";
            string fileId;
            using (var uploadStream = file.OpenReadStream())
            {
                fileId = await _googleDriveService.SubirArchivoStream(uploadStream, folderId, fileName, contentType);
            }

            // Reemplazar foto desactiva la anterior en BD pero no borra en Drive (#138)
            return await _repo.GuardarFoto(iCveInstrumento, iCveUsuario, fileId, fileName);
        }

        public async Task<(Stream Stream, string ContentType, string FileName)> DescargarFoto(int iCveInstrumento, int iCveUsuario)
        {
            var ctx = await _repo.ObtenerContextoFoto(iCveInstrumento);
            if (ctx != null && !await _repo.PuedeConsultarParcela(iCveUsuario, ctx.iCveParcela))
                throw new UnauthorizedAccessException("No tiene permiso para consultar esta fotografía.");

            if (ctx == null || string.IsNullOrWhiteSpace(ctx.cFileIdFoto))
                throw new FileNotFoundException("El instrumento no tiene fotografía cargada.");

            var stream = await _googleDriveService.DescargarArchivo(ctx.cFileIdFoto);
            string fileName = string.IsNullOrWhiteSpace(ctx.cNombreArchivoFoto) ? $"mazorcas_{iCveInstrumento}.jpg" : ctx.cNombreArchivoFoto;
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            string contentType = ext switch
            {
                ".png" => "image/png",
                ".heic" => "image/heic",
                _ => "image/jpeg"
            };

            return (stream, contentType, fileName);
        }

        private static (bool EsValida, string Ext, string ContentType) DetectarFormatoPorFirma(byte[] b)
        {
            // JPEG: FF D8 FF
            if (b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF)
                return (true, ".jpg", "image/jpeg");

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47 &&
                b[4] == 0x0D && b[5] == 0x0A && b[6] == 0x1A && b[7] == 0x0A)
                return (true, ".png", "image/png");

            // HEIC/HEIF: bytes 4..7 == "ftyp" y brand en 8..11 (heic, heix, hevc, hevx, mif1, msf1)
            string ftyp = Encoding.ASCII.GetString(b, 4, 4);
            if (ftyp == "ftyp")
            {
                string brand = Encoding.ASCII.GetString(b, 8, 4);
                if (brand == "heic" || brand == "heix" || brand == "hevc" || brand == "hevx" || brand == "mif1" || brand == "msf1")
                    return (true, ".heic", "image/heic");
            }

            return (false, string.Empty, string.Empty);
        }

        private static string SanitizarNombre(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return "SIN_DATO";
            string limpio = Regex.Replace(valor.Trim(), @"[^a-zA-Z0-9_\-]+", "_");
            return string.IsNullOrWhiteSpace(limpio) ? "SIN_DATO" : limpio;
        }
    }
}
