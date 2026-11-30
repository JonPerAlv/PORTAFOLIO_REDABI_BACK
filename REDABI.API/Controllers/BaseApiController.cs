using Microsoft.AspNetCore.Mvc;
using REDABI.Utility;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.API.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected async Task<IActionResult> HandleAsync<T>(Func<Task<T>> func, string successMsg)
        {
            var rsp = new Response<T>();
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                rsp.status = true;
                rsp.msg = successMsg;
                rsp.value = await func();
                sw.Stop();
                Console.WriteLine($"[BaseApiController] HandleAsync<{typeof(T).Name}> elapsed ms: {sw.ElapsedMilliseconds}");
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
                rsp.value = default;
            }
            return Ok(rsp);
        }

        protected async Task<IActionResult> HandleAsync(Func<Task<object>> func, string successMsg)
        {
            var rsp = new Response<object>();
            try
            {
                rsp.status = true;
                rsp.msg = successMsg;
                rsp.value = await func();
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
                rsp.value = null;
            }
            return Ok(rsp);
        }

        protected int? ObtenerIdUsuarioLogueado()
        {
            var cve = User.FindFirst("iCveUsuario")?.Value;
            if (int.TryParse(cve, out int idCve) && idCve >= 0)
                return idCve;

            foreach (var c in User.FindAll(System.Security.Claims.ClaimTypes.NameIdentifier))
            {
                if (int.TryParse(c.Value, out int id) && id >= 0)
                    return id;
            }

            var idClaim = User.FindFirst("id")?.Value;
            if (int.TryParse(idClaim, out int idAlt) && idAlt >= 0)
                return idAlt;

            return null;
        }

        protected int? ObtenerIdUsuarioActual()
        {
            return ObtenerIdUsuarioLogueado();
        }

        protected (int? EntidadEfectiva, int? TecnicoEfectivo, bool EsNivelCentral) ResolverAmbitoTerritorial(int? entidadSolicitada = null, int? tecnicoSolicitado = null)
        {
            var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            
            // Roles NC / Central / Admin (0 = Admin, 6 = NC Admin, 3 = Validador Central, 14 = N23 NC, 19 = APB-DG, 21 = N23 Nacional, etc.)
            bool esNivelCentral = RolesSistema.EsNivelCentral(rolClaim, User.IsInRole("Administrador"));

            if (esNivelCentral)
            {
                // El rol NC / Admin SÍ puede escoger libremente la entidad a supervisar o consultar nacional si viene null/0
                return (entidadSolicitada > 0 ? entidadSolicitada : null, tecnicoSolicitado > 0 ? tecnicoSolicitado : null, true);
            }

            // Para roles Estatales y Técnicos, la entidad se restringe a la suya en el Token JWT
            var entidadToken = User.FindFirst("iCveEntidadFederativa")?.Value;
            int? entidadForzada = int.TryParse(entidadToken, out int eId) && eId > 0 ? eId : null;

            // Oficinas Centrales (23) sin estado consulta todo el país, pero no cuenta como Nivel Central:
            // EsNivelCentral también abre validaciones NC y la CLABE sin enmascarar, y este rol es solo consulta.
            // Con estado asignado sigue el camino estatal de abajo.
            if (rolClaim == RolesSistema.OficinasCentrales && entidadForzada == null)
                return (entidadSolicitada > 0 ? entidadSolicitada : null, tecnicoSolicitado > 0 ? tecnicoSolicitado : null, false);

            // Detección dinámica sin hardcoding: Si el usuario cuenta con iCveTecnico asignado en su token, se confina a su titularidad.
            // Para roles operativos estatales (sin técnico asignado), pueden supervisar todo su estado libremente.
            var tecnicoToken = User.FindFirst("iCveTecnico")?.Value;
            int? tecnicoForzado = null;
            if (int.TryParse(tecnicoToken, out int tId) && tId > 0)
            {
                tecnicoForzado = tId;
            }
            else
            {
                tecnicoForzado = tecnicoSolicitado > 0 ? tecnicoSolicitado : null;
            }

            // Si un usuario operativo (no central) no tiene entidad asignada ni técnico asignado,
            // se restringe a -1 para prevenir fuga de información del padrón nacional.
            if (entidadForzada == null && tecnicoForzado == null)
            {
                entidadForzada = -1;
            }

            return (entidadForzada, tecnicoForzado, false);
        }

        protected async Task<bool> ValidarPermisoRol(string cRutaPagina, string operacion)
        {
            var rolClaim = User.FindFirst("iCveRol")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";
            if (User.IsInRole("Administrador") || rolClaim == "0")
                return true;

            if (!int.TryParse(rolClaim, out int idRol))
                return false;

            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(REDABI.Utility.ConnectionUtils.GetConnStr());
                await conn.OpenAsync();
                var parameters = new Dapper.DynamicParameters();
                parameters.Add("@iCveRol", idRol);

                var permisos = await Dapper.SqlMapper.QueryAsync<dynamic>(
                    conn, "dbo.MIG_Permisos_LeerPorRol", parameters, commandType: System.Data.CommandType.StoredProcedure);

                var lista = permisos.ToList();
                var permiso = lista.FirstOrDefault(p => 
                    string.Equals((string)p.cRuta, cRutaPagina, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty((string)p.cRuta) && ((string)p.cRuta).EndsWith(cRutaPagina, StringComparison.OrdinalIgnoreCase)));

                // Si no tiene registro en MIG_RolOperacion para esta página, pero es rol de supervisión estatal / central con ámbito resuelto,
                // no bloquear la consulta salvo que explícitamente se le revoque.
                if (permiso == null)
                {
                    // Los roles de supervisión (Estatal 2, 12, 13 o NC 3, 4, 14) pueden consultar sus vistas por defecto
                    if (operacion.Equals("consulta", StringComparison.OrdinalIgnoreCase) || operacion.Equals("acceso", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                    return false;
                }

                bool bAcceso = permiso.bAcceso != null && (bool)permiso.bAcceso;
                if (!bAcceso) return false;

                return operacion.ToLowerInvariant() switch
                {
                    "acceso"        => bAcceso,
                    "consulta"      => permiso.bConsulta != null && (bool)permiso.bConsulta,
                    "registro"      => permiso.bRegistro != null && (bool)permiso.bRegistro,
                    "actualizacion" => permiso.bActualizacion != null && (bool)permiso.bActualizacion,
                    "observaciones" => permiso.bObservaciones != null && (bool)permiso.bObservaciones,
                    "reportes"      => permiso.bReportes != null && (bool)permiso.bReportes,
                    _               => false
                };
            }
            catch
            {
                return false;
            }
        }

        protected static string EnmascararDatoFinanciero(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return "";
            string limpio = valor.Trim();
            if (limpio.Length <= 4)
                return new string('*', limpio.Length);
            return new string('*', limpio.Length - 4) + limpio.Substring(limpio.Length - 4);
        }
    }
}
