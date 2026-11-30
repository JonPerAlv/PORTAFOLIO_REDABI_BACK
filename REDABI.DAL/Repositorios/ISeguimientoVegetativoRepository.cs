using REDABI.Model.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public interface ISeguimientoVegetativoRepository
    {
        Task<List<SeguimientoVegetativoDTO>> ListarPorComunidad(int iCveComunidad);
        Task<List<SeguimientoVegetativoDTO>> ListarPorProductor(int iCveProductor);
        Task<List<CatEtapaFenologicaDTO>> ListarEtapasFenologicas();
        Task<int> InsertarSeguimiento(InsertarSeguimientoVegetativoDTO dto, string? fotoUrl, string? driveFileId);
    }
}
