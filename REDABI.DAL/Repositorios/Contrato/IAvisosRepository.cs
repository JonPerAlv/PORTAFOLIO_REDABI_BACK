using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IAvisosRepository
    {
        Task<List<REDABI_AvisoDTO>> Listar(bool soloActivos = true, int iCveUsuario = 0);
        Task<REDABI_AvisoDTO?> Obtener(int id);
        Task<REDABI_AvisoDTO> Upsert(REDABI_AvisoDTO modelo);
        Task<bool> Eliminar(int id);
        Task<bool> ConfirmarLectura(int iCveAviso, int iCveUsuario, short? iRespuesta = null);
        Task<List<REDABI_AvisoConfirmacionDTO>> ConsultarConfirmaciones(int iCveAviso);
    }
}
