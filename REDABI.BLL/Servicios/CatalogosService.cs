using AutoMapper;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using REDABI.Model;
using System.Linq;

namespace REDABI.BLL.Servicios
{
    public class CatalogosService : ICatalogosService
    {
        private readonly IREDABI_Repository _iREDABI_Repository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<REDABI_CatCargoTecnico> _cargoRepo;
        private readonly IGenericRepository<REDABI_CatCategoriaCultivo> _categoriaRepo;
        private readonly IGenericRepository<REDABI_CatCultivoSistema> _cultivoSistemaRepo;
        private readonly IGenericRepository<Cat_PerfilAcademico> _perfilRepo;
        private readonly IGenericRepository<REDABI_CatPuesto> _puestoRepo;
        private readonly IGenericRepository<REDABI_CatUniversidad> _universidadRepo;
        private readonly IGenericRepository<REDABI_CatPosesion> _posesionRepo;
        private readonly IGenericRepository<REDABI_CatInstrumentoAcreditaPosesion> _instrumentoAcreditaPosesionRepo;
        private readonly IGenericRepository<REDABI_CatEstadoTerreno> _estadoTerrenoRepo;
        private readonly IGenericRepository<REDABI_CatTipoCultivo> _tipoCultivoRepo;
        private readonly IGenericRepository<REDABI_CatCultivoPredominante> _cultivoPredominanteRepo;
        private readonly IGenericRepository<REDABI_CatTopoforma> _topoformaRepo;
        private readonly IGenericRepository<REDABI_CatTipoSuelo> _tipoSueloRepo;
        private readonly IGenericRepository<REDABI_CatHabitoCrecimiento> _habitoCrecimientoRepo;
        private readonly IGenericRepository<REDABI_Programa> _programaRepo;
        private readonly IGenericRepository<REDABI_ProductorPrograma> _productorProgramaRepo;
        private readonly IGenericRepository<REDABI_CatRegimenHidrico> _regimenHidricoRepo;
        private readonly IGenericRepository<REDABI_CatEstatusOperacion> _estatusOperacionRepo;
        private readonly IGenericRepository<REDABI_CatRazaMaiz> _razaMaizRepo;
        private readonly IGenericRepository<REDABI_CatEstatusAcademico> _estatusAcademicoRepo;
        private readonly IGenericRepository<REDABI_CatGradoAcademico> _gradoAcademicoRepo;
        private readonly IGenericRepository<REDABI_CatGrupoIndigena> _grupoIndigenaRepo;
        private readonly IGenericRepository<REDABI_CatLenguaIndigena> _lenguaIndigenaRepo;
        private readonly IGenericRepository<REDABI_CatSexo> _sexoRepo;

        public CatalogosService(
            IREDABI_Repository iREDABI_Repository,
            IMapper mapper,
            IGenericRepository<REDABI_CatCargoTecnico> cargoRepo,
            IGenericRepository<REDABI_CatCategoriaCultivo> categoriaRepo,
            IGenericRepository<REDABI_CatCultivoSistema> cultivoSistemaRepo,
            IGenericRepository<Cat_PerfilAcademico> perfilRepo,
            IGenericRepository<REDABI_CatPuesto> puestoRepo,
            IGenericRepository<REDABI_CatUniversidad> universidadRepo,
            IGenericRepository<REDABI_CatPosesion> posesionRepo,
            IGenericRepository<REDABI_CatInstrumentoAcreditaPosesion> instrumentoAcreditaPosesionRepo,
            IGenericRepository<REDABI_CatEstadoTerreno> estadoTerrenoRepo,
            IGenericRepository<REDABI_CatTipoCultivo> tipoCultivoRepo,
            IGenericRepository<REDABI_CatCultivoPredominante> cultivoPredominanteRepo,
            IGenericRepository<REDABI_CatTopoforma> topoformaRepo,
            IGenericRepository<REDABI_CatTipoSuelo> tipoSueloRepo,
            IGenericRepository<REDABI_CatHabitoCrecimiento> habitoCrecimientoRepo,
            IGenericRepository<REDABI_Programa> programaRepo,
            IGenericRepository<REDABI_ProductorPrograma> productorProgramaRepo,
            IGenericRepository<REDABI_CatRegimenHidrico> regimenHidricoRepo,
            IGenericRepository<REDABI_CatEstatusOperacion> estatusOperacionRepo,
            IGenericRepository<REDABI_CatRazaMaiz> razaMaizRepo,
            IGenericRepository<REDABI_CatEstatusAcademico> estatusAcademicoRepo,
            IGenericRepository<REDABI_CatGradoAcademico> gradoAcademicoRepo,
            IGenericRepository<REDABI_CatGrupoIndigena> grupoIndigenaRepo,
            IGenericRepository<REDABI_CatLenguaIndigena> lenguaIndigenaRepo,
            IGenericRepository<REDABI_CatSexo> sexoRepo)
        {
            _iREDABI_Repository = iREDABI_Repository;
            _mapper = mapper;
            _cargoRepo = cargoRepo;
            _categoriaRepo = categoriaRepo;
            _cultivoSistemaRepo = cultivoSistemaRepo;
            _perfilRepo = perfilRepo;
            _puestoRepo = puestoRepo;
            _universidadRepo = universidadRepo;
            _posesionRepo = posesionRepo;
            _instrumentoAcreditaPosesionRepo = instrumentoAcreditaPosesionRepo;
            _estadoTerrenoRepo = estadoTerrenoRepo;
            _tipoCultivoRepo = tipoCultivoRepo;
            _cultivoPredominanteRepo = cultivoPredominanteRepo;
            _topoformaRepo = topoformaRepo;
            _tipoSueloRepo = tipoSueloRepo;
            _habitoCrecimientoRepo = habitoCrecimientoRepo;
            _programaRepo = programaRepo;
            _productorProgramaRepo = productorProgramaRepo;
            _regimenHidricoRepo = regimenHidricoRepo;
            _estatusOperacionRepo = estatusOperacionRepo;
            _razaMaizRepo = razaMaizRepo;
            _estatusAcademicoRepo = estatusAcademicoRepo;
            _gradoAcademicoRepo = gradoAcademicoRepo;
            _grupoIndigenaRepo = grupoIndigenaRepo;
            _lenguaIndigenaRepo = lenguaIndigenaRepo;
            _sexoRepo = sexoRepo;
        }

        public async Task<List<REDABI_CatRegionEntidadDTO>> Leer_Lista_REDABI_CatRegionEntidad(int iCveEntidadFederativa)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatRegionEntidad(iCveEntidadFederativa);
        }

        public async Task<List<REDABI_CatCargoTecnicoDTO>> Leer_Lista_REDABI_CatCargoTecnico(bool? bActivo = null)
        {
            var q = await _cargoRepo.Consultar(c => !bActivo.HasValue || c.bActivo == bActivo.Value);
            var list = q.ToList();
            return _mapper.Map<List<REDABI_CatCargoTecnicoDTO>>(list);
        }

        public async Task<List<REDABI_CatCategoriaCultivoDTO>> Leer_Lista_REDABI_CatCategoriaCultivo(bool? bActivo = null)
        {
            var q = await _categoriaRepo.Consultar(c => !bActivo.HasValue || c.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatCategoriaCultivoDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatGrupoIndigenaDTO>> Leer_Lista_REDABI_CatGrupoIndigena()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatGrupoIndigena();
        }

        public async Task<List<REDABI_CatLenguaIndigenaDTO>> Leer_Lista_REDABI_CatLenguaIndigena()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatLenguaIndigena();
        }

        public async Task<List<REDABI_CatCultivoSistemaDTO>> Leer_Lista_REDABI_CatCultivoSistema(int iCveCategoriaCultivo)
        {
            var q = await _cultivoSistemaRepo.Consultar(c => c.iCveCategoriaCultivo == iCveCategoriaCultivo && c.bActivo == true);
            return _mapper.Map<List<REDABI_CatCultivoSistemaDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatCultivoSistemaDTO>> Leer_Lista_REDABI_CatCultivoSistemaCompleto()
        {
            var q = await _cultivoSistemaRepo.Consultar();
            return _mapper.Map<List<REDABI_CatCultivoSistemaDTO>>(q.ToList());
        }

        // CRUD
        public async Task<bool> REDABI_CatCargoTecnico_Upsert(REDABI_CatCargoTecnicoDTO item)
        {
            if (item.iCveCargoTecnico == 0)
            {
                var model = _mapper.Map<REDABI_CatCargoTecnico>(item);
                await _cargoRepo.Crear(model);
                return true;
            }

            var existing = await _cargoRepo.Obtener(c => c.iCveCargoTecnico == item.iCveCargoTecnico);
            if (existing == null) return false;
            existing.cDescCargoTecnico = item.cDescCargoTecnico;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            return await _cargoRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatCategoriaCultivo_Upsert(REDABI_CatCategoriaCultivoDTO item)
        {
            if (item.iCveCategoriaCultivo == 0)
            {
                var model = _mapper.Map<REDABI_CatCategoriaCultivo>(item);
                await _categoriaRepo.Crear(model);
                return true;
            }

            var existing = await _categoriaRepo.Obtener(c => c.iCveCategoriaCultivo == item.iCveCategoriaCultivo);
            if (existing == null) return false;
            existing.cDescCategoriaCultivo = item.cDescCategoriaCultivo;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            return await _categoriaRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatCultivoSistema_Upsert(REDABI_CatCultivoSistemaDTO item)
        {
            if (item.iCveCultivoSistema == 0)
            {
                var model = _mapper.Map<REDABI_CatCultivoSistema>(item);
                await _cultivoSistemaRepo.Crear(model);
                return true;
            }

            var existing = await _cultivoSistemaRepo.Obtener(c => c.iCveCultivoSistema == item.iCveCultivoSistema);
            if (existing == null) return false;
            existing.cDescCultivoSistema = item.cDescCultivoSistema;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            existing.iCveCategoriaCultivo = item.iCveCategoriaCultivo ?? existing.iCveCategoriaCultivo;
            return await _cultivoSistemaRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatPerfilAcademico_Upsert(Cat_PerfilAcademicoDTO item)
        {
            if (item.iCvePerfilAcademico == 0)
            {
                var model = _mapper.Map<Cat_PerfilAcademico>(item);
                await _perfilRepo.Crear(model);
                return true;
            }

            var existing = await _perfilRepo.Obtener(p => p.iCvePerfilAcademico == item.iCvePerfilAcademico);
            if (existing == null) return false;
            existing.cDescPerfilAcademico = item.cDescPerfilAcademico;
            existing.bActivo = item.bActivo;
            return await _perfilRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatPuestoDTO>> Leer_Lista_REDABI_CatPuesto(bool? bActivo = null)
        {
            var q = await _puestoRepo.Consultar(p => !bActivo.HasValue || p.bActivo.GetValueOrDefault() == bActivo.Value);
            return _mapper.Map<List<REDABI_CatPuestoDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatPuesto_Upsert(REDABI_CatPuestoDTO item)
        {
            if (item.iCvePuesto == 0)
            {
                var model = _mapper.Map<REDABI_CatPuesto>(item);
                await _puestoRepo.Crear(model);
                return true;
            }

            var existing = await _puestoRepo.Obtener(p => p.iCvePuesto == item.iCvePuesto);
            if (existing == null) return false;
            existing.cDescPuesto = item.cDescPuesto;
            existing.bActivo = item.bActivo;
            return await _puestoRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatUniversidadDTO>> Leer_Lista_REDABI_CatUniversidad(int? iCveEntidadFederativa = null, bool? bActivo = null)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatUniversidad(iCveEntidadFederativa, bActivo);
        }

        public async Task<bool> REDABI_CatUniversidad_Upsert(REDABI_CatUniversidadDTO item)
        {
            return await _iREDABI_Repository.REDABI_CatUniversidad_Upsert(item);
        }

        public async Task<bool> Seed_REDABI_CatUniversidad()
        {
            string csvPath = @"c:\GIT\REDABI\Universidades.csv";
            return await _iREDABI_Repository.REDABI_SeedUniversidades(csvPath);
        }

        public async Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico()
        {
            return await _iREDABI_Repository.Leer_Cat_PerfilAcademico();
        }

        public async Task<List<REDABI_CatPosesionDTO>> Leer_Lista_REDABI_CatPosesion(bool? bActivo = null)
        {
            var q = await _posesionRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatPosesionDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatInstrumentoAcreditaPosesionDTO>> Leer_Lista_REDABI_CatInstrumentoAcreditaPosesion(bool? bActivo = null)
        {
            var q = await _instrumentoAcreditaPosesionRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatInstrumentoAcreditaPosesionDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatEstadoTerrenoDTO>> Leer_Lista_REDABI_CatEstadoTerreno(bool? bActivo = null)
        {
            var q = await _estadoTerrenoRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatEstadoTerrenoDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatTipoCultivoDTO>> Leer_Lista_REDABI_CatTipoCultivo(bool? bActivo = null)
        {
            var q = await _tipoCultivoRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatTipoCultivoDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatCultivoPredominanteDTO>> Leer_Lista_REDABI_CatCultivoPredominante(bool? bActivo = null)
        {
            var q = await _cultivoPredominanteRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatCultivoPredominanteDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatPosesion_Upsert(REDABI_CatPosesionDTO item)
        {
            if (item.iCvePosesion == 0)
            {
                var model = _mapper.Map<REDABI_CatPosesion>(item);
                await _posesionRepo.Crear(model);
                return true;
            }

            var existing = await _posesionRepo.Obtener(p => p.iCvePosesion == item.iCvePosesion);
            if (existing == null) return false;
            existing.cDescPosesion = item.cDescPosesion;
            existing.bActivo = item.bActivo;
            return await _posesionRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatTopoformaDTO>> Leer_Lista_REDABI_CatTopoforma(bool? bActivo = null)
        {
            var q = await _topoformaRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatTopoformaDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatTopoforma_Upsert(REDABI_CatTopoformaDTO item)
        {
            if (item.iCveTopoforma == 0)
            {
                var model = _mapper.Map<REDABI_CatTopoforma>(item);
                await _topoformaRepo.Crear(model);
                return true;
            }

            var existing = await _topoformaRepo.Obtener(p => p.iCveTopoforma == item.iCveTopoforma);
            if (existing == null) return false;
            existing.cDescTopoforma = item.cDescTopoforma;
            existing.bActivo = item.bActivo;
            return await _topoformaRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatTipoSueloDTO>> Leer_Lista_REDABI_CatTipoSuelo(bool? bActivo = null)
        {
            var q = await _tipoSueloRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatTipoSueloDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatTipoSuelo_Upsert(REDABI_CatTipoSueloDTO item)
        {
            if (item.iCveTipoSuelo == 0)
            {
                var model = _mapper.Map<REDABI_CatTipoSuelo>(item);
                await _tipoSueloRepo.Crear(model);
                return true;
            }

            var existing = await _tipoSueloRepo.Obtener(p => p.iCveTipoSuelo == item.iCveTipoSuelo);
            if (existing == null) return false;
            existing.cDescTipoSuelo = item.cDescTipoSuelo;
            existing.bActivo = item.bActivo;
            return await _tipoSueloRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatHabitoCrecimientoDTO>> Leer_Lista_REDABI_CatHabitoCrecimiento(bool? bActivo = null)
        {
            var q = await _habitoCrecimientoRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatHabitoCrecimientoDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatHabitoCrecimiento_Upsert(REDABI_CatHabitoCrecimientoDTO item)
        {
            if (item.iCveHabitoCrecimiento == 0)
            {
                var model = _mapper.Map<REDABI_CatHabitoCrecimiento>(item);
                await _habitoCrecimientoRepo.Crear(model);
                return true;
            }

            var existing = await _habitoCrecimientoRepo.Obtener(p => p.iCveHabitoCrecimiento == item.iCveHabitoCrecimiento);
            if (existing == null) return false;
            existing.cDescHabitoCrecimiento = item.cDescHabitoCrecimiento;
            existing.bActivo = item.bActivo;
            return await _habitoCrecimientoRepo.Editar(existing);
        }

        public async Task<List<REDABI_CatRazaMaizDTO>> Leer_Lista_REDABI_CatRazaMaiz(bool? bActivo = null)
        {
            var q = await _razaMaizRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatRazaMaizDTO>>(q.ToList());
        }

        public async Task<List<REDABI_ProgramaDTO>> Leer_Lista_REDABI_Programa(bool? bActivo = null)
        {
            var q = await _programaRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_ProgramaDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_Programa_Upsert(REDABI_ProgramaDTO item)
        {
            if (item.iCvePrograma == 0)
            {
                var model = _mapper.Map<REDABI_Programa>(item);
                await _programaRepo.Crear(model);
                return true;
            }

            var existing = await _programaRepo.Obtener(p => p.iCvePrograma == item.iCvePrograma);
            if (existing == null) return false;
            existing.cDescPrograma = item.cDescPrograma;
            existing.bActivo = item.bActivo;
            return await _programaRepo.Editar(existing);
        }

        public async Task<List<REDABI_ProductorProgramaDTO>> Leer_Lista_REDABI_ProductorPrograma(int iCveProductor)
        {
            var q = await _productorProgramaRepo.Consultar(p => p.iCveProductor == iCveProductor);
            return _mapper.Map<List<REDABI_ProductorProgramaDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_ProductorPrograma_Guardar(REDABI_ProductorProgramaDTO item)
        {
            try
            {
                var existing = await _productorProgramaRepo.Obtener(p => p.iCveProductor == item.iCveProductor && p.iCvePrograma == item.iCvePrograma);
                if (existing != null) 
                {
                    existing.cDescripcionOtro = item.cDescripcionOtro;
                    await _productorProgramaRepo.Editar(existing);
                    return true;
                }

                var model = _mapper.Map<REDABI_ProductorPrograma>(item);
                await _productorProgramaRepo.Crear(model);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR REDABI_ProductorPrograma_Guardar] {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[INNER ERROR] {ex.InnerException.Message}");
                }
                throw;
            }
        }

        public async Task<bool> REDABI_ProductorPrograma_Eliminar(int iCveProductor, int iCvePrograma)
        {
            var existing = await _productorProgramaRepo.Obtener(p => p.iCveProductor == iCveProductor && p.iCvePrograma == iCvePrograma);
            if (existing == null) return false;
            return await _productorProgramaRepo.Eliminar(existing);
        }

        public async Task<List<REDABI_CatSexoDTO>> Leer_Lista_REDABI_CatSexo()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatSexo();
        }

        public async Task<List<REDABI_CatGradoAcademicoDTO>> Leer_Lista_REDABI_CatGradoAcademico()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatGradoAcademico();
        }

        public async Task<List<REDABI_CatEstatusAcademicoDTO>> Leer_Lista_REDABI_CatEstatusAcademico()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatEstatusAcademico();
        }

        public async Task<List<REDABI_CatCicloProductivoDTO>> Leer_Lista_REDABI_CatCicloProductivo(bool? bActivo = null)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatCicloProductivo(bActivo);
        }

        public async Task<List<REDABI_CatRegimenHidricoDTO>> Leer_Lista_REDABI_CatRegimenHidrico(bool? bActivo = null)
        {
            var q = await _regimenHidricoRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatRegimenHidricoDTO>>(q.ToList());
        }

        public async Task<List<REDABI_CatEstatusOperacionDTO>> Leer_Lista_REDABI_CatEstatusOperacion(bool? bActivo = null)
        {
            var q = await _estatusOperacionRepo.Consultar(p => !bActivo.HasValue || p.bActivo == bActivo.Value);
            return _mapper.Map<List<REDABI_CatEstatusOperacionDTO>>(q.ToList());
        }

        public async Task<bool> REDABI_CatEstatusAcademico_Upsert(REDABI_CatEstatusAcademicoDTO item)
        {
            if (item.iCveEstatusAcademico == 0)
            {
                var model = _mapper.Map<REDABI_CatEstatusAcademico>(item);
                if (model.bActivo == null) model.bActivo = true;
                if (model.bEstatus == null) model.bEstatus = true;
                await _estatusAcademicoRepo.Crear(model);
                return true;
            }

            var existing = await _estatusAcademicoRepo.Obtener(c => c.iCveEstatusAcademico == item.iCveEstatusAcademico);
            if (existing == null) return false;
            existing.cDescEstatusAcademico = item.cDescEstatusAcademico;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            if (item.iOrden.HasValue) existing.iOrden = item.iOrden.Value;
            return await _estatusAcademicoRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatGradoAcademico_Upsert(REDABI_CatGradoAcademicoDTO item)
        {
            if (item.iCveGradoAcademico == 0)
            {
                var model = _mapper.Map<REDABI_CatGradoAcademico>(item);
                if (model.bActivo == null) model.bActivo = true;
                if (model.bEstatus == null) model.bEstatus = true;
                await _gradoAcademicoRepo.Crear(model);
                return true;
            }

            var existing = await _gradoAcademicoRepo.Obtener(c => c.iCveGradoAcademico == item.iCveGradoAcademico);
            if (existing == null) return false;
            existing.cDescGradoAcademico = item.cDescGradoAcademico;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            if (item.iOrden.HasValue) existing.iOrden = item.iOrden.Value;
            return await _gradoAcademicoRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatGrupoIndigena_Upsert(REDABI_CatGrupoIndigenaDTO item)
        {
            if (item.iCveGrupoIndigena == 0)
            {
                var model = _mapper.Map<REDABI_CatGrupoIndigena>(item);
                if (model.bActivo == null) model.bActivo = true;
                await _grupoIndigenaRepo.Crear(model);
                return true;
            }

            var existing = await _grupoIndigenaRepo.Obtener(c => c.iCveGrupoIndigena == item.iCveGrupoIndigena);
            if (existing == null) return false;
            existing.cDescGrupoIndigena = item.cDescGrupoIndigena;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            return await _grupoIndigenaRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatLenguaIndigena_Upsert(REDABI_CatLenguaIndigenaDTO item)
        {
            if (item.iCveLenguaIndigena == 0)
            {
                var model = _mapper.Map<REDABI_CatLenguaIndigena>(item);
                if (model.bActivo == null) model.bActivo = true;
                await _lenguaIndigenaRepo.Crear(model);
                return true;
            }

            var existing = await _lenguaIndigenaRepo.Obtener(c => c.iCveLenguaIndigena == item.iCveLenguaIndigena);
            if (existing == null) return false;
            existing.cDescLenguaIndigena = item.cDescLenguaIndigena;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            return await _lenguaIndigenaRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatRazaMaiz_Upsert(REDABI_CatRazaMaizDTO item)
        {
            if (item.iCveRazaMaiz == 0)
            {
                var model = _mapper.Map<REDABI_CatRazaMaiz>(item);
                await _razaMaizRepo.Crear(model);
                return true;
            }

            var existing = await _razaMaizRepo.Obtener(c => c.iCveRazaMaiz == item.iCveRazaMaiz);
            if (existing == null) return false;
            existing.cDescRazaMaiz = item.cDescRazaMaiz;
            existing.bActivo = item.bActivo;
            return await _razaMaizRepo.Editar(existing);
        }

        public async Task<bool> REDABI_CatSexo_Upsert(REDABI_CatSexoDTO item)
        {
            if (item.iCveSexo == 0)
            {
                var model = _mapper.Map<REDABI_CatSexo>(item);
                if (model.bActivo == null) model.bActivo = true;
                await _sexoRepo.Crear(model);
                return true;
            }

            var existing = await _sexoRepo.Obtener(c => c.iCveSexo == item.iCveSexo);
            if (existing == null) return false;
            existing.cDescSexo = item.cDescSexo;
            existing.bActivo = item.bActivo ?? existing.bActivo;
            return await _sexoRepo.Editar(existing);
        }

        public async Task<List<dynamic>> Leer_Lista_Errores()
        {
            return await _iREDABI_Repository.Leer_Lista_Errores();
        }

        public async Task<List<REDABI_ConfiguracionSistemaDTO>> Leer_ConfiguracionSistema()
        {
            return await _iREDABI_Repository.REDABI_ConfiguracionSistema_Listar();
        }

        public async Task<REDABI_ConfiguracionSistemaDTO?> Leer_ConfiguracionSistema_PorClave(string cClave)
        {
            return await _iREDABI_Repository.REDABI_ConfiguracionSistema_ObtenerPorClave(cClave);
        }

        public async Task<bool> Guardar_ConfiguracionSistema(REDABI_ConfiguracionSistemaDTO item, int? iCveUsuario = null)
        {
            return await _iREDABI_Repository.REDABI_ConfiguracionSistema_Upsert(item, iCveUsuario);
        }
    }
}



