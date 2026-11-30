using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public interface IFileCompressorService
    {
        Task<MemoryStream> CompressFileAsync(IFormFile file);
        Task<MemoryStream> CompressStreamAsync(Stream inputStream, string fileName, string contentType);
    }
}
