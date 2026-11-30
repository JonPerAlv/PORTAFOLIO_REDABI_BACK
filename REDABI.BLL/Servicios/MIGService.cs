using AutoMapper;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;

namespace REDABI.BLL.Servicios
{
    public class MIGService : IMIGService
    {
        private readonly IREDABI_Repository _iREDABI_Repository;
        private readonly IMapper _mapper;

        public MIGService(IREDABI_Repository iREDABI_Repository, IMapper mapper)
        {
            _iREDABI_Repository = iREDABI_Repository;
            _mapper = mapper;
        }

        public async Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico()
        {
            return await _iREDABI_Repository.Leer_Cat_PerfilAcademico();
        }
    }
}
