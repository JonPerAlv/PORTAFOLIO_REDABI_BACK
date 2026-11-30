using Microsoft.AspNetCore.Http;
using REDABI.DTO;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IIndicadoresMaizService
    {
        Task<IMCatalogosDTO> ObtenerCatalogos(bool bSoloActivos = true);
        Task<List<IMModuloDTO>> ListarModulos(int iCveUsuario, int? iCveCiclo = null);
        Task<IMInstrumentoDTO> ObtenerInstrumento(int iCveParcela, int? iCveCiclo, int iCveUsuario);
        Task<bool> GuardarInstrumento(int iCveInstrumento, int iCveUsuario, IMInstrumentoDTO dto);
        Task<bool> FinalizarInstrumento(int iCveInstrumento, int iCveUsuario);
        Task<bool> ReabrirInstrumento(int iCveInstrumento, int iCveUsuario);
        Task<IMFotoDTO> SubirFoto(int iCveInstrumento, int iCveUsuario, IFormFile file);
        Task<(Stream Stream, string ContentType, string FileName)> DescargarFoto(int iCveInstrumento, int iCveUsuario);
    }
}
