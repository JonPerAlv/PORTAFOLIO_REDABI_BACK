using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IIndicadoresMaizRepository
    {
        Task<IMCatalogosDTO> ObtenerCatalogos(bool bSoloActivos = true);
        Task<List<IMModuloDTO>> ListarModulos(int iCveUsuario, int? iCveCiclo = null);
        Task<bool> PuedeConsultarParcela(int iCveUsuario, int iCveParcela);
        Task<bool> EsTecnicoDueno(int iCveUsuario, int iCveTecnico);
        Task<IMInstrumentoDTO> ObtenerInstrumento(int iCveParcela, int? iCveCiclo, int iCveUsuario);
        Task<bool> GuardarInstrumento(int iCveInstrumento, int iCveUsuario, IMInstrumentoDTO dto);
        Task<bool> FinalizarInstrumento(int iCveInstrumento, int iCveUsuario);
        Task<bool> ReabrirInstrumento(int iCveInstrumento, int iCveUsuario);
        Task<IMInstrumentoFotoContextoDTO?> ObtenerContextoFoto(int iCveInstrumento);
        Task<IMFotoDTO> GuardarFoto(int iCveInstrumento, int iCveUsuario, string cFileIdFoto, string cNombreArchivoFoto);
    }
}
