using Microsoft.AspNetCore.Http;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios;
using REDABI.Model.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class SeguimientoVegetativoService : ISeguimientoVegetativoService
    {
        private readonly ISeguimientoVegetativoRepository _seguimientoRepo;
        private readonly IGoogleDriveService _googleDriveService;
        private readonly IFileCompressorService _fileCompressorService;

        public SeguimientoVegetativoService(
            ISeguimientoVegetativoRepository seguimientoRepo,
            IGoogleDriveService googleDriveService,
            IFileCompressorService fileCompressorService)
        {
            _seguimientoRepo = seguimientoRepo;
            _googleDriveService = googleDriveService;
            _fileCompressorService = fileCompressorService;
        }

        public async Task<List<CatEtapaFenologicaDTO>> ListarEtapasFenologicas()
        {
            return await _seguimientoRepo.ListarEtapasFenologicas();
        }

        public async Task<List<SeguimientoVegetativoDTO>> ListarPorComunidad(int iCveComunidad)
        {
            return await _seguimientoRepo.ListarPorComunidad(iCveComunidad);
        }

        public async Task<List<SeguimientoVegetativoDTO>> ListarPorProductor(int iCveProductor)
        {
            return await _seguimientoRepo.ListarPorProductor(iCveProductor);
        }

        public async Task<object> RegistrarAvance(InsertarSeguimientoVegetativoDTO dto, IFormFile? foto)
        {
            string? fileId = null;
            string? fotoUrl = null;

            if (foto != null && foto.Length > 0)
            {
                string extension = Path.GetExtension(foto.FileName);
                if (string.IsNullOrEmpty(extension)) extension = ".jpg";
                string fileName = $"Fenologico_{dto.iCveComunidad}_{dto.iCveEtapaFenologica}_{DateTime.Now:yyyyMMddHHmmss}{extension}";

                // 1. Guardar copia local en wwwroot/Uploads/Seguimiento/
                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Seguimiento");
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

                fotoUrl = $"Uploads/Seguimiento/{fileName}";

                // 2. Intentar respaldo en Google Drive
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

            int id = await _seguimientoRepo.InsertarSeguimiento(dto, fotoUrl, fileId);
            return new { iCveSeguimiento = id, fileId, fotoUrl };
        }
    }
}
