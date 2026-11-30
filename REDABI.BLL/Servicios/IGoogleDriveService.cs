using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public interface IGoogleDriveService
    {
        Task<string> SubirArchivo(IFormFile file, string folderId, string newFileName = null);
        Task<string> SubirArchivoStream(Stream stream, string folderId, string fileName, string contentType);
        Task<Stream> DescargarArchivo(string fileId);
        Task EliminarArchivo(string fileId);
        Task<string> ObtenerOCrearCarpeta(string folderName, string parentFolderId);
        Task<string> ObtenerOCrearRutaCarpetas(string baseFolderId, params string[] subFolderNames);
        Task<string> SubirArchivoEnSubcarpeta(IFormFile file, string parentFolderId, string subFolderName, string newFileName = null);
        Task MoverArchivo(string fileId, string currentParentFolderId, string targetParentFolderId);
    }
}
