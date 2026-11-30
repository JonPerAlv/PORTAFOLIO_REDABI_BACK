using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Text.RegularExpressions;

namespace REDABI.BLL.Servicios
{
    public class CargaMasivaService : ICargaMasivaService
    {
        private readonly ICargaMasivaRepository _cargaMasivaRepository;

        public CargaMasivaService(ICargaMasivaRepository cargaMasivaRepository)
        {
            _cargaMasivaRepository = cargaMasivaRepository;
        }

        public async Task<ResultadoValidacionCargaMasivaDTO> ValidarCargaMasiva(List<TecnicoCargaMasivaDTO> registros)
        {
            var resultado = new ResultadoValidacionCargaMasivaDTO();
            
            foreach (var registro in registros)
            {
                registro.Errores.Clear();
                registro.Advertencias.Clear();
                registro.EsValido = true;

                // 1. Validar CURP
                if (string.IsNullOrWhiteSpace(registro.CURP))
                {
                    registro.Errores.Add("CURP es requerida");
                    registro.EsValido = false;
                }
                else if (!Validaciones.CurpValida(registro.CURP))
                {
                    registro.Errores.Add("CURP no tiene formato válido");
                    registro.EsValido = false;
                }
                else
                {
                    // Verificar que no exista en técnicos
                    var existeTecnico = await _cargaMasivaRepository.ExisteTecnicoPorCURP(registro.CURP);
                    if (existeTecnico)
                    {
                        registro.Errores.Add("Ya existe un técnico con esta CURP");
                        registro.EsValido = false;
                    }
                }

                // 2. Validar correo electrónico
                if (string.IsNullOrWhiteSpace(registro.CorreoElectronico))
                {
                    registro.Errores.Add("Correo electrónico es requerido");
                    registro.EsValido = false;
                }
                else if (!ValidarFormatoEmail(registro.CorreoElectronico))
                {
                    registro.Errores.Add("Correo electrónico no tiene formato válido");
                    registro.EsValido = false;
                }
                else
                {
                    // Verificar que no esté en uso por otro usuario
                    var existeUsuario = await _cargaMasivaRepository.ExisteUsuarioPorEmail(registro.CorreoElectronico);
                    if (existeUsuario)
                    {
                        registro.Errores.Add("El correo ya está registrado para otro usuario");
                        registro.EsValido = false;
                    }
                }

                // 3. Validar nombre y apellidos
                if (string.IsNullOrWhiteSpace(registro.Nombre))
                {
                    registro.Errores.Add("Nombre es requerido");
                    registro.EsValido = false;
                }

                if (string.IsNullOrWhiteSpace(registro.PrimerApellido))
                {
                    registro.Errores.Add("Primer apellido es requerido");
                    registro.EsValido = false;
                }

                if (string.IsNullOrWhiteSpace(registro.SegundoApellido))
                {
                    registro.Errores.Add("Segundo apellido es requerido");
                    registro.EsValido = false;
                }

                // 3b. Validar teléfono
                if (string.IsNullOrWhiteSpace(registro.Telefono))
                {
                    registro.Errores.Add("Teléfono es requerido");
                    registro.EsValido = false;
                }
                else if (registro.Telefono.Length < 10)
                {
                    registro.Errores.Add("El teléfono debe tener al menos 10 dígitos");
                    registro.EsValido = false;
                }

                // 4. Validar y resolver entidad federativa
                if (string.IsNullOrWhiteSpace(registro.Entidad))
                {
                    registro.Errores.Add("Entidad federativa es requerida");
                    registro.EsValido = false;
                }
                else
                {
                    var entidad = await _cargaMasivaRepository.BuscarEntidadPorNombre(registro.Entidad);
                    if (entidad != null)
                    {
                        registro.iCveEntidadFederativa = entidad.iCveEntidadFederativa;
                    }
                    else
                    {
                        registro.Errores.Add($"Entidad '{registro.Entidad}' no encontrada en el catálogo");
                        registro.EsValido = false;
                    }
                }

                // 5. Validar y resolver municipio
                if (string.IsNullOrWhiteSpace(registro.Municipio))
                {
                    registro.Errores.Add("Municipio es requerido");
                    registro.EsValido = false;
                }
                else if (registro.iCveEntidadFederativa.HasValue)
                {
                    var municipio = await _cargaMasivaRepository.BuscarMunicipioPorNombre(registro.iCveEntidadFederativa.Value, registro.Municipio);
                    if (municipio != null)
                    {
                        registro.iCveMunicipio = municipio.iCveMunicipio;
                    }
                    else
                    {
                        registro.Errores.Add($"Municipio '{registro.Municipio}' no encontrado para la entidad '{registro.Entidad}'");
                        registro.EsValido = false;
                    }
                }
            }

            resultado.Registros = registros;
            resultado.RegistrosValidos = registros.Count(r => r.EsValido);
            resultado.RegistrosInvalidos = registros.Count(r => !r.EsValido);

            return resultado;
        }

        public async Task<ResultadoCargaMasivaDTO> ProcesarCargaMasiva(CargaMasivaRequestDTO request)
        {
            var resultado = new ResultadoCargaMasivaDTO
            {
                TotalProcesados = request.Registros.Count,
                Detalles = new List<ResultadoCargaDetalleDTO>()
            };

            foreach (var registro in request.Registros)
            {
                var detalle = new ResultadoCargaDetalleDTO
                {
                    NumeroFila = registro.NumeroFila,
                    CURP = registro.CURP,
                    Nombre = $"{registro.Nombre} {registro.PrimerApellido} {registro.SegundoApellido}".Trim()
                };

                try
                {
                    // Validar que el registro sea válido
                    if (!registro.EsValido)
                    {
                        detalle.Exitoso = false;
                        detalle.Mensaje = "Registro inválido: " + string.Join(", ", registro.Errores);
                        resultado.Fallidos++;
                        resultado.Detalles.Add(detalle);
                        continue;
                    }

                    // Crear el técnico
                    var tecnicoDTO = new V_DatosTecnicoDTO
                    {
                        cNombre = registro.Nombre,
                        cPrimerApellido = registro.PrimerApellido,
                        cSegundoApellido = registro.SegundoApellido,
                        cCURP = registro.CURP,
                        cEmail = registro.CorreoElectronico,
                        cTelefono = registro.Telefono,
                        iCveEntidadFederativa = registro.iCveEntidadFederativa,
                        iCveMunicipio = registro.iCveMunicipio,
                        iCveUsuarioRegistro = request.iCveUsuarioRegistro,
                        iCveUsuarioUltimaActualizacion = request.iCveUsuarioRegistro,
                        iCveEstatusOperacion = 7, // Estatus por defecto (Activo o según catálogo)
                        dFechaIngreso = DateTime.Now,
                        // Valores por defecto para campos requeridos
                        iCveTecnicoCargo = null, // Cargo por defecto - ajustar según necesidad
                        iCvePerfilAcademico = null // Perfil por defecto - ajustar según necesidad
                    };

                    var resultado_creacion = await _cargaMasivaRepository.CrearTecnico(tecnicoDTO);

                    if (resultado_creacion > 0)
                    {
                        detalle.Exitoso = true;
                        detalle.Mensaje = "Técnico creado exitosamente";
                        resultado.Exitosos++;
                    }
                    else
                    {
                        detalle.Exitoso = false;
                        detalle.Mensaje = "No se pudo crear el técnico";
                        resultado.Fallidos++;
                    }
                }
                catch (Exception ex)
                {
                    detalle.Exitoso = false;
                    detalle.Mensaje = $"Error: {ex.Message}";
                    resultado.Fallidos++;
                }

                resultado.Detalles.Add(detalle);
            }

            return resultado;
        }

        private bool ValidarFormatoEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
    }
}
