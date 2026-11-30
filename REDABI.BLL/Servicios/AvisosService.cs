using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class AvisosService : IAvisosService
    {
        private readonly IAvisosRepository _repository;

        public AvisosService(IAvisosRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<REDABI_AvisoDTO>> Listar(bool soloActivos = true, int iCveUsuario = 0)
        {
            return await _repository.Listar(soloActivos, iCveUsuario);
        }

        public async Task<REDABI_AvisoDTO?> Obtener(int id)
        {
            return await _repository.Obtener(id);
        }

        public async Task<REDABI_AvisoDTO> Upsert(REDABI_AvisoDTO modelo)
        {
            return await _repository.Upsert(modelo);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repository.Eliminar(id);
        }

        public async Task<bool> ConfirmarLectura(int iCveAviso, int iCveUsuario, short? iRespuesta = null)
        {
            return await _repository.ConfirmarLectura(iCveAviso, iCveUsuario, iRespuesta);
        }

        public async Task<List<REDABI_AvisoConfirmacionDTO>> ConsultarConfirmaciones(int iCveAviso)
        {
            return await _repository.ConsultarConfirmaciones(iCveAviso);
        }
    }
}
