using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class ModulosInnovacionService : IModulosInnovacionService
    {
        private readonly IModulosInnovacionRepository _repository;

        public ModulosInnovacionService(IModulosInnovacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<REDABI_ModulosInnovacionDTO>> ListaPorComunidad(int iCveComunidad)
        {
            return await _repository.ListaPorComunidad(iCveComunidad);
        }

        public async Task<REDABI_ModulosInnovacionDTO?> Detalle(int id)
        {
            return await _repository.Detalle(id);
        }

        public async Task<REDABI_ModulosInnovacionDTO> Crear(REDABI_ModulosInnovacionDTO modelo)
        {
            modelo.dFechaRegistro = DateTime.Now;
            modelo.bActivo = true;
            return await _repository.Crear(modelo);
        }

        public async Task<bool> Editar(REDABI_ModulosInnovacionDTO modelo)
        {
            return await _repository.Editar(modelo);
        }

        public async Task<bool> Eliminar(int id, int usuarioBaja)
        {
            return await _repository.Eliminar(id);
        }
    }
}
