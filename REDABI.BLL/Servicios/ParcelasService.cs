using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class ParcelasService : IParcelasService
    {
        private readonly IParcelasRepository _repository;

        public ParcelasService(IParcelasRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<REDABI_ParcelaDTO>> ListaPorProductor(int iCveProductor)
        {
            return await _repository.ListaPorProductor(iCveProductor);
        }

        public async Task<REDABI_ParcelaDTO?> ListaPorComunidad(int iCveComunidad)
        {
            return await _repository.ListaPorComunidad(iCveComunidad);
        }

        public async Task<string> ObtenerSiguienteClaveMAIC(int iCveComunidad, int iCveEntidadFederativa, int iCveMunicipio, string cLocalidad)
        {
            return await _repository.ObtenerSiguienteClaveMAIC(iCveComunidad, iCveEntidadFederativa, iCveMunicipio, cLocalidad);
        }

        public async Task<REDABI_ParcelaDTO?> Detalle(int id)
        {
            return await _repository.Detalle(id);
        }

        public async Task<REDABI_ParcelaDTO> Crear(REDABI_ParcelaDTO modelo)
        {
            modelo.dFechaRegistro = DateTime.Now;
            modelo.bActivo = true;
            return await _repository.Crear(modelo);
        }

        public async Task<bool> Editar(REDABI_ParcelaDTO modelo)
        {
            return await _repository.Editar(modelo);
        }

        public async Task<bool> Eliminar(int id, int usuarioBaja)
        {
            return await _repository.Eliminar(id);
        }

        public async Task<List<REDABI_Parcelas_VariedadeDTO>> Variedades_Listar(int iCveParcela)
        {
            return await _repository.Variedades_Listar(iCveParcela);
        }

        public async Task<REDABI_Parcelas_VariedadeDTO> Variedades_Crear(REDABI_Parcelas_VariedadeDTO modelo)
        {
            modelo.bActivo = true;
            return await _repository.Variedades_Crear(modelo);
        }

        public async Task<bool> Variedades_Editar(REDABI_Parcelas_VariedadeDTO modelo)
        {
            return await _repository.Variedades_Editar(modelo);
        }

        public async Task<bool> Variedades_Eliminar(int id)
        {
            return await _repository.Variedades_Eliminar(id);
        }

        public async Task<List<REDABI_Parcelas_CultivosAsociadoDTO>> CultivosAsociados_Listar(int iCveParcela)
        {
            return await _repository.CultivosAsociados_Listar(iCveParcela);
        }

        public async Task<REDABI_Parcelas_CultivosAsociadoDTO> CultivosAsociados_Crear(REDABI_Parcelas_CultivosAsociadoDTO modelo)
        {
            modelo.bActivo = true;
            return await _repository.CultivosAsociados_Crear(modelo);
        }

        public async Task<bool> CultivosAsociados_Editar(REDABI_Parcelas_CultivosAsociadoDTO modelo)
        {
            return await _repository.CultivosAsociados_Editar(modelo);
        }

        public async Task<bool> CultivosAsociados_Eliminar(int id)
        {
            return await _repository.CultivosAsociados_Eliminar(id);
        }
    }
}
