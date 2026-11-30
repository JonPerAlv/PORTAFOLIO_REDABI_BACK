using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IModulosInnovacionService
    {
        Task<List<REDABI_ModulosInnovacionDTO>> ListaPorComunidad(int iCveComunidad);
        Task<REDABI_ModulosInnovacionDTO?> Detalle(int id);
        Task<REDABI_ModulosInnovacionDTO> Crear(REDABI_ModulosInnovacionDTO modelo);
        Task<bool> Editar(REDABI_ModulosInnovacionDTO modelo);
        Task<bool> Eliminar(int id, int usuarioBaja);
    }
}
