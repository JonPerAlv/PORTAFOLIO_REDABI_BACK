using AutoMapper;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class UnidadesService : IUnidadesService
    {
        private readonly IREDABI_Repository _iREDABI_Repository;
        private readonly IMapper _mapper;

        public UnidadesService(IREDABI_Repository iREDABI_Repository, IMapper mapper)
        {
            _iREDABI_Repository = iREDABI_Repository;
            _mapper = mapper;
        }

        public async Task<List<CatEntidadFederativaDTO>?> Leer_CatEntidadFederativa()
        {
            return await _iREDABI_Repository.Leer_CatEntidadFederativa();
        }

        public async Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa)
        {
            return await _iREDABI_Repository.Leer_CatMunicipios(iCveEntidadFederativa);
        }
    }
}
