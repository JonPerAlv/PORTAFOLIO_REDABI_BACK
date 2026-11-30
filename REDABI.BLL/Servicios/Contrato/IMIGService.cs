using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IMIGService
    {
        Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico();
    }
}
