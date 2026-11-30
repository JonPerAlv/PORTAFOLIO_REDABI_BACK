using AutoMapper;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model;
using Microsoft.EntityFrameworkCore;
using REDABI.Utility;

namespace REDABI.BLL.Servicios
{
    public class AdminService : IAdminService
    {
        private readonly IGenericRepository<MIG_Usuarios> _usuariosRepo;
        private readonly IGenericRepository<V_UsuarioRolDetalle> _vUsuarioRolDetalleRepo;
        private readonly IGenericRepository<MIG_CatRol> _rolesRepo;
        private readonly IGenericRepository<V_MIG_RolPaginaPermisos> _permisosRepo;
        private readonly IGenericRepository<MIG_RolOperacion> _rolOperacionRepo;
        private readonly IGenericRepository<MIG_UsuariosAcceso> _usuariosAccesoRepo;
        private readonly IUsuariosRepository _usuariosRepository;
        private readonly IMapper _mapper;

        public AdminService(
            IGenericRepository<MIG_Usuarios> usuariosRepo,
            IGenericRepository<V_UsuarioRolDetalle> vUsuarioRolDetalleRepo,
            IGenericRepository<MIG_CatRol> rolesRepo,
            IGenericRepository<V_MIG_RolPaginaPermisos> permisosRepo,
            IGenericRepository<MIG_RolOperacion> rolOperacionRepo,
            IGenericRepository<MIG_UsuariosAcceso> usuariosAccesoRepo,
            IUsuariosRepository usuariosRepository,
            IMapper mapper)
        {
            _usuariosRepo = usuariosRepo;
            _vUsuarioRolDetalleRepo = vUsuarioRolDetalleRepo;
            _rolesRepo = rolesRepo;
            _permisosRepo = permisosRepo;
            _rolOperacionRepo = rolOperacionRepo;
            _usuariosAccesoRepo = usuariosAccesoRepo;
            _usuariosRepository = usuariosRepository;
            _mapper = mapper;
        }

        // ==================== GESTIÓN DE USUARIOS ====================

        public async Task<V_UsuarioRolDetalleDTO> ObtenerUsuarioDetallado(int iCveUsuario)
        {
            var usuario = await _usuariosRepository.ObtenerUsuarioDetalladoSP(iCveUsuario);
            return _mapper.Map<V_UsuarioRolDetalleDTO>(usuario);
        }

        public async Task<List<MIG_UsuariosListaDTO>> ObtenerListaUsuarios(MIG_UsuariosListaDTO? filtro)
        {
            // El SP MIG_Usuarios_Read ya trae los nombres de Rol y Estatus unidos desde SQL
            return await _usuariosRepository.ListaUsuarios(filtro ?? new MIG_UsuariosListaDTO());
        }

        public async Task<bool> CrearUsuario(MIG_UsuariosDTO usuario)
        {
            try
            {
                // Forzar valores por defecto si no vienen
                usuario.iCveEstatus = usuario.iCveEstatus ?? 1;
                usuario.iCveRol = usuario.iCveRol ?? 2; // Rol por defecto (ej. Técnico)

                if (string.IsNullOrEmpty(usuario.cPassword))
                {
                    usuario.cPassword = Encrypt.GetSHA256("ingres@123");
                }
                else
                {
                    usuario.cPassword = Encrypt.GetSHA256(usuario.cPassword);
                }

                int idCreado = await _usuariosRepository.CrearUsuarioSP(usuario);
                return idCreado > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en CrearUsuario (SP): {ex.Message}");
                throw;
            }
        }

        public async Task<bool> EditarUsuario(MIG_UsuariosDTO usuario)
        {
            try
            {
                if (usuario.bHabilitado2FA.HasValue && usuario.iCveUsuario.HasValue)
                {
                    await _usuariosRepository.Configurar2FA(usuario.iCveUsuario.Value, usuario.bHabilitado2FA.Value, usuario.bHabilitado2FA.Value ? "EMAIL_2FA" : "");
                }
                return await _usuariosRepository.EditarUsuarioSP(usuario);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en EditarUsuario (SP): {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CambiarPasswordAdmin(int iCveUsuario, string cNuevaPassword, int iCveUsuarioAdmin)
        {
            try
            {
                string passwordEncriptada = string.IsNullOrEmpty(cNuevaPassword) 
                    ? Encrypt.GetSHA256("ingres@123") 
                    : Encrypt.GetSHA256(cNuevaPassword);

                return await _usuariosRepository.CambiarPasswordSP(iCveUsuario, passwordEncriptada);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en CambiarPasswordAdmin (SP): {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeshabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            var usuario = await _usuariosRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Estatus 3 = Deshabilitado
            usuario.iCveEstatus = 3;
            usuario.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuario);
        }

        public async Task<bool> HabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            var usuario = await _usuariosRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Estatus 1 = Activo
            usuario.iCveEstatus = 1;
            usuario.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuario);
        }

        public async Task<bool> DesbloquearUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            return await _usuariosRepository.DesbloquearUsuario(iCveUsuario, iCveUsuarioAdmin);
        }

        // ==================== GESTIÓN DE ROLES ====================

        public async Task<List<MIG_CatRolDTO>> ObtenerRoles()
        {
            try
            {
                var rolesSP = await _usuariosRepository.ObtenerRolesSP();
                if (rolesSP != null && rolesSP.Any())
                {
                    return rolesSP;
                }
            }
            catch (Exception)
            {
                // Fallback a EF si el SP tuviese alguna eventualidad
            }

            var query = await _rolesRepo.Consultar(r => r.iCveEstatus == 1);
            var rolesConUsuarios = query.Select(r => new MIG_CatRolDTO
            {
                iCveRol = r.iCveRol,
                cDescRol = r.cDescRol,
                iCveEstatus = r.iCveEstatus,
                dFechaRegistro = r.dFechaRegistro,
                dFechaultimaActualizacion = r.dFechaultimaActualizacion,
                totalUsuarios = r.MIG_Usuarios.Count(u => u.iCveEstatus == 1) // Cuenta usuarios activos
            }).ToList();

            return rolesConUsuarios;
        }

        public async Task<bool> CrearRol(MIG_CatRolDTO rol)
        {
            int estatus = rol.iCveEstatus ?? 1;
            string desc = rol.cDescRol ?? "";
            int id = await _usuariosRepository.CrearRolSP(desc, estatus);
            return id > 0;
        }

        public async Task<bool> EditarRol(MIG_CatRolDTO rol)
        {
if (!rol.iCveRol.HasValue || rol.iCveRol.Value <= 0)
            {
                return false;
            }
            int estatus = rol.iCveEstatus ?? 1;
            string desc = rol.cDescRol ?? "";
            return await _usuariosRepository.EditarRolSP(rol.iCveRol.Value, desc, estatus);
        }

        public async Task<List<V_MIG_RolPaginaPermisosDTO>> ObtenerPermisosPorRol(int iCveRol)
        {
            var permisos = await _permisosRepo.Consultar(p => 
                p.iCveRol == iCveRol && 
                p.iCveEstatusRol == 1 &&
                p.bActivoHerramienta == true &&
                p.bActivoPagina == true);

            return _mapper.Map<List<V_MIG_RolPaginaPermisosDTO>>(permisos.ToList());
        }

        public async Task<bool> ActualizarPermiso(MIG_RolOperacionDTO permiso)
        {
            var permisoExistente = await _rolOperacionRepo.Obtener(p => 
                p.iCveRol == permiso.iCveRol && 
                p.iCvePagina == permiso.iCvePagina);

            if (permisoExistente == null)
            {
                // Crear nuevo permiso
                var nuevoPermiso = _mapper.Map<MIG_RolOperacion>(permiso);
                nuevoPermiso.dFechaUltimaActualizacion = DateTime.Now;
                await _rolOperacionRepo.Crear(nuevoPermiso);
                return true;
            }
            else
            {
                // Actualizar permiso existente
                permisoExistente.bAcceso = permiso.bAcceso;
                permisoExistente.bConsulta = permiso.bConsulta;
                permisoExistente.bRegistro = permiso.bRegistro;
                permisoExistente.bActualizacion = permiso.bActualizacion;
                permisoExistente.bObservaciones = permiso.bObservaciones;
                permisoExistente.bReportes = permiso.bReportes;
                permisoExistente.dFechaUltimaActualizacion = DateTime.Now;

                return await _rolOperacionRepo.Editar(permisoExistente);
            }
        }

        // ==================== ESTADÍSTICAS ====================

        public async Task<dynamic> ObtenerEstadisticasGenerales()
        {
            var totalUsuarios = await _usuariosRepo.Consultar();
            var usuariosActivos = totalUsuarios.Count(u => u.iCveEstatus == 1);
            var usuariosInactivos = totalUsuarios.Count(u => u.iCveEstatus == 2);
            var usuariosDeshabilitados = totalUsuarios.Count(u => u.iCveEstatus == 3);

            var roles = await _rolesRepo.Consultar();
            var totalRoles = roles.Count();

            return new
            {
                totalUsuarios = totalUsuarios.Count(),
                usuariosActivos,
                usuariosInactivos,
                usuariosDeshabilitados,
                totalRoles,
                fechaConsulta = DateTime.Now
            };
        }

        public async Task<List<MIG_UsuariosAccesoDTO>> ObtenerHistorialAccesos(int? iCveUsuario, int top = 50)
        {
            IQueryable<MIG_UsuariosAcceso> query;

            if (iCveUsuario.HasValue)
            {
                query = await _usuariosAccesoRepo.Consultar(a => a.iCveUsuario == iCveUsuario.Value);
            }
            else
            {
                query = await _usuariosAccesoRepo.Consultar();
            }

            var accesos = query
                .OrderByDescending(a => a.dFechaUltimoAcceso)
                .Take(top)
                .ToList();

            return _mapper.Map<List<MIG_UsuariosAccesoDTO>>(accesos);
        }

        // ==================== REPORTES ====================

        public async Task<List<MIG_UsuariosListaDTO>> ReporteUsuarios(AdminFiltrosReporteDTO filtros)
        {
            return await _usuariosRepository.ReporteUsuariosSP(filtros);
        }

        public async Task<V_DatosTecnicoDTO?> BuscarTecnicoPorCURP(string cCURP)
        {
            return await _usuariosRepository.BuscarTecnicoPorCURP(cCURP);
        }
    }
}
