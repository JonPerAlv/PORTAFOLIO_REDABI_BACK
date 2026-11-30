using REDABI.DTO;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface ICargaMasivaRepository
    {
        Task<bool> ExisteTecnicoPorCURP(string curp);
        Task<bool> ExisteUsuarioPorEmail(string email);
        Task<CatEntidadFederativaDTO?> BuscarEntidadPorNombre(string nombre);
        Task<CatMunicipioDTO?> BuscarMunicipioPorNombre(int iCveEntidadFederativa, string nombre);
        Task<int> CrearTecnico(V_DatosTecnicoDTO tecnico);
    }
}
