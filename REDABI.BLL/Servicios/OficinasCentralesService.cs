using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class OficinasCentralesService : IOficinasCentralesService
    {
        private readonly IOficinasCentralesRepository _repository;

        public OficinasCentralesService(IOficinasCentralesRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<REDABI_OCResumenDTO>> ObtenerResumen(int? idEntidad)
        {
            return await _repository.ObtenerResumen(idEntidad);
        }

        public async Task<List<REDABI_OCTendenciaDTO>> ObtenerTendencia(int? idEntidad, int iDias)
        {
            return await _repository.ObtenerTendencia(idEntidad, iDias);
        }

        public async Task<List<REDABI_OCEmbudoDTO>> ObtenerEmbudo(int? idEntidad)
        {
            return await _repository.ObtenerEmbudo(idEntidad);
        }

        /// <summary>
        /// Los filtros llegan como la cadena del enum y aquí se vuelven el número del SP. Se parsean a mano y
        /// no con binding de enum porque [ApiController] respondería 400 ante un valor desconocido, y el
        /// contrato es 200 siempre: un valor no reconocido simplemente no filtra.
        /// </summary>
        public async Task<REDABI_OCTecnicosDTO> ObtenerTecnicos(int? idEntidad, int iPagina, int iTamPagina, string? cBusqueda, string? cGrupoAvance, string? cNivelActividad, string? cOrden)
        {
            int? iGrupoAvance = Enum.TryParse(cGrupoAvance, true, out REDABI_OCGrupoAvance grupo) && Enum.IsDefined(grupo) ? (int)grupo : null;
            int? iNivelActividad = Enum.TryParse(cNivelActividad, true, out REDABI_OCNivelActividad nivel) && Enum.IsDefined(nivel) ? (int)nivel : null;

            return await _repository.ObtenerTecnicos(idEntidad, iPagina, iTamPagina, cBusqueda, iGrupoAvance, iNivelActividad, cOrden?.ToLowerInvariant());
        }

        public async Task<List<REDABI_OCTecnicosDistribucionDTO>> ObtenerTecnicosDistribucion(int? idEntidad)
        {
            return await _repository.ObtenerTecnicosDistribucion(idEntidad);
        }

        public async Task<List<REDABI_OCRevisionEtapaDTO>> ObtenerRevisionesEtapas(int? idEntidad)
        {
            return await _repository.ObtenerRevisionesEtapas(idEntidad);
        }

        public async Task<List<REDABI_OCEnCorreccionDTO>> ObtenerEnCorreccion(int? idEntidad)
        {
            return await _repository.ObtenerEnCorreccion(idEntidad);
        }

        public async Task<List<REDABI_OCConfigDTO>> ObtenerConfig()
        {
            return await _repository.ObtenerConfig();
        }

        public async Task<REDABI_OCActualizarDTO> Actualizar(int? idEntidad, int idUsuario)
        {
            return await _repository.Actualizar(idEntidad, idUsuario);
        }
    }
}
