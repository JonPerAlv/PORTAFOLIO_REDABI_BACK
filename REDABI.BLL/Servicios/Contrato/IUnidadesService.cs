using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IUnidadesService
    {
        Task<List<CatEntidadFederativaDTO>?> Leer_CatEntidadFederativa();
        Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa);
    }
}
