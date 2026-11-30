using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using Google;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using System.Net;

namespace REDABI.BLL.Servicios
{
    public class GoogleDriveService : IGoogleDriveService
    {
        private readonly string[] Scopes = { DriveService.Scope.DriveFile, DriveService.Scope.Drive };
        private readonly string ApplicationName = "REDABI Documentos";
        private readonly DriveService _service;

        public GoogleDriveService()
        {
            string? envJson = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS_JSON")
                           ?? Environment.GetEnvironmentVariable("GoogleDrive__CredentialsJson");

            if (string.IsNullOrWhiteSpace(envJson))
            {
                throw new InvalidOperationException(
                    "Las credenciales de Google Drive no están configuradas. Defina la variable de entorno GOOGLE_APPLICATION_CREDENTIALS_JSON.");
            }

            var credential = GoogleCredential.FromJson(envJson).CreateScoped(Scopes);

            _service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });
        }

        public async Task<string> SubirArchivo(IFormFile file, string folderId, string newFileName = null)
        {
            using (var stream = file.OpenReadStream())
            {
                return await SubirArchivoStream(stream, folderId, newFileName ?? file.FileName, file.ContentType);
            }
        }

        public async Task<string> SubirArchivoStream(Stream stream, string folderId, string fileName, string contentType)
        {
            int maxRetries = 4;
            int delayMs = 1500;
            long initialStreamPosition = stream.CanSeek ? stream.Position : 0;
            var random = new Random();

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    if (stream.CanSeek)
                    {
                        stream.Position = initialStreamPosition;
                    }

                    var fileMetadata = new Google.Apis.Drive.v3.Data.File()
                    {
                        Name = fileName,
                        Parents = new[] { folderId }
                    };

                    var request = _service.Files.Create(fileMetadata, stream, contentType);
                    request.Fields = "id";
                    request.SupportsAllDrives = true;
                    request.QuotaUser = Guid.NewGuid().ToString("N");

                    var results = await request.UploadAsync();

                    if (results.Status == Google.Apis.Upload.UploadStatus.Failed)
                    {
                        var ex = results.Exception;
                        bool isRateLimit = ex != null && (
                            ex is GoogleApiException gEx && ((int)gEx.HttpStatusCode == 429 || (int)gEx.HttpStatusCode == 503 || (int)gEx.HttpStatusCode == 500)
                            || (ex.Message != null && (ex.Message.Contains("TooManyRequests") || ex.Message.Contains("429")))
                        );

                        if (isRateLimit && attempt < maxRetries)
                        {
                            int jitter = random.Next(200, 800);
                            await Task.Delay(delayMs + jitter);
                            delayMs *= 2;
                            continue;
                        }

                        throw ex ?? new Exception("Error subiendo archivo a Google Drive.");
                    }

                    return request.ResponseBody?.Id;
                }
                catch (GoogleApiException ex) when (((int)ex.HttpStatusCode == 429 || (int)ex.HttpStatusCode == 503 || (int)ex.HttpStatusCode == 500 || ex.Message.Contains("TooManyRequests")) && attempt < maxRetries)
                {
                    int jitter = random.Next(200, 800);
                    await Task.Delay(delayMs + jitter);
                    delayMs *= 2;
                }
                catch (Exception ex) when (ex.Message != null && ex.Message.Contains("TooManyRequests") && attempt < maxRetries)
                {
                    int jitter = random.Next(200, 800);
                    await Task.Delay(delayMs + jitter);
                    delayMs *= 2;
                }
            }

            throw new Exception("Se excedió el número de intentos para subir el archivo debido a saturación temporal en Google Drive. Por favor, reintenta en unos momentos.");
        }

        public async Task<Stream> DescargarArchivo(string fileId)
        {
            int maxRetries = 3;
            int delayMs = 1000;
            var random = new Random();

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var request = _service.Files.Get(fileId);
                    request.SupportsAllDrives = true;
                    request.QuotaUser = Guid.NewGuid().ToString("N");

                    var stream = new MemoryStream();
                    // DownloadAsync no lanza: deja el error en el progreso. Sin revisarlo, un archivo
                    // ilegible se entregaba como PDF de 0 bytes y los reintentos nunca corrian.
                    var progreso = await request.DownloadAsync(stream);
                    if (progreso.Status == Google.Apis.Download.DownloadStatus.Failed)
                        throw progreso.Exception ?? new Exception("Error al descargar archivo de Google Drive.");
                    stream.Position = 0;
                    return stream;
                }
                catch (GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound)
                {
                    throw new FileNotFoundException("El archivo ya no está disponible en el almacenamiento.", ex);
                }
                catch (GoogleApiException ex) when (((int)ex.HttpStatusCode == 429 || (int)ex.HttpStatusCode == 503 || ex.Message.Contains("TooManyRequests")) && attempt < maxRetries)
                {
                    int jitter = random.Next(200, 600);
                    await Task.Delay(delayMs + jitter);
                    delayMs *= 2;
                }
                catch (Exception ex) when (ex.Message != null && ex.Message.Contains("TooManyRequests") && attempt < maxRetries)
                {
                    int jitter = random.Next(200, 600);
                    await Task.Delay(delayMs + jitter);
                    delayMs *= 2;
                }
            }

            throw new Exception("Error al descargar archivo de Google Drive por saturación temporal.");
        }

        public async Task EliminarArchivo(string fileId)
        {
            int maxRetries = 3;
            int delayMs = 1000;
            var random = new Random();

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var request = _service.Files.Delete(fileId);
                    request.SupportsAllDrives = true;
                    request.QuotaUser = Guid.NewGuid().ToString("N");
                    await request.ExecuteAsync();
                    return;
                }
                catch (GoogleApiException ex) when (((int)ex.HttpStatusCode == 429 || (int)ex.HttpStatusCode == 503 || ex.Message.Contains("TooManyRequests")) && attempt < maxRetries)
                {
                    int jitter = random.Next(200, 600);
                    await Task.Delay(delayMs + jitter);
                    delayMs *= 2;
                }
                catch (Exception ex)
                {
                    // File might not exist or no permission
                    Console.WriteLine($"Error deleting file {fileId}: {ex.Message}");
                    return;
                }
            }
        }

        public async Task<string> ObtenerOCrearCarpeta(string folderName, string parentFolderId)
        {
            // Search for existing folder
            var listRequest = _service.Files.List();
            listRequest.Q = $"name = '{folderName}' and mimeType = 'application/vnd.google-apps.folder' and '{parentFolderId}' in parents and trashed = false";
            listRequest.Fields = "files(id, name)";
            listRequest.SupportsAllDrives = true;
            listRequest.IncludeItemsFromAllDrives = true;
            listRequest.QuotaUser = Guid.NewGuid().ToString("N");
            var existingFolders = await listRequest.ExecuteAsync();

            if (existingFolders.Files != null && existingFolders.Files.Count > 0)
                return existingFolders.Files[0].Id;

            // Create new folder
            var folderMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = folderName,
                MimeType = "application/vnd.google-apps.folder",
                Parents = new[] { parentFolderId }
            };
            var createRequest = _service.Files.Create(folderMetadata);
            createRequest.Fields = "id";
            createRequest.SupportsAllDrives = true;
            createRequest.QuotaUser = Guid.NewGuid().ToString("N");
            var folder = await createRequest.ExecuteAsync();
            return folder.Id;
        }

        public async Task<string> ObtenerOCrearRutaCarpetas(string baseFolderId, params string[] subFolderNames)
        {
            string currentParent = baseFolderId;
            foreach (var folderName in subFolderNames)
            {
                if (string.IsNullOrWhiteSpace(folderName)) continue;
                string safeName = folderName.Trim().Replace("'", "\\'");
                currentParent = await ObtenerOCrearCarpeta(safeName, currentParent);
            }
            return currentParent;
        }

        public async Task<string> SubirArchivoEnSubcarpeta(IFormFile file, string parentFolderId, string subFolderName, string newFileName = null)
        {
            string subFolderId = await ObtenerOCrearCarpeta(subFolderName, parentFolderId);
            return await SubirArchivo(file, subFolderId, newFileName);
        }

        public async Task MoverArchivo(string fileId, string currentParentFolderId, string targetParentFolderId)
        {
            var updateRequest = _service.Files.Update(new Google.Apis.Drive.v3.Data.File(), fileId);
            updateRequest.AddParents = targetParentFolderId;
            updateRequest.RemoveParents = currentParentFolderId;
            updateRequest.SupportsAllDrives = true;
            await updateRequest.ExecuteAsync();
        }
    }
}
