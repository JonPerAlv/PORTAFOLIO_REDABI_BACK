using AutoMapper;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Model;
using REDABI.Utility;

namespace REDABI.BLL.Servicios
{
    public class TecnicosService : ITecnicosService
    {
        private readonly IMapper _mapper;
        private readonly IREDABI_Repository _iREDABI_Repository;
        private readonly IEmailService _emailService;

        public TecnicosService(IMapper mapper, IREDABI_Repository REDABIRepository, IEmailService emailService)
        {
            _mapper = mapper;
            _iREDABI_Repository = REDABIRepository;
            _emailService = emailService;
        }

        public async Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico)
        {
            var result = await _iREDABI_Repository.Leer_V_DatosTecnico(iCveTecnico);
            return result;
        }

        public async Task<List<V_DatosTecnicoDTO>?> REDABI_Leer_Lista_V_DatosTecnico(REDABI_TecnicoDTO item)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_V_DatosTecnico(item);
        }

        public async Task<List<V_DatosTecnico_ConteosDTO>?> REDABI_Leer_Lista_V_DatosTecnico_Conteos(REDABI_TecnicoDTO item)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_V_DatosTecnico_Conteos(item);
        }

        public async Task<int> REDABI_ADD_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            string advertencia;
            REDABI.Utility.Validaciones.ValidarCURPCompleta(item.cCURP, out advertencia);

            int result = await _iREDABI_Repository.REDABI_ADD_V_DatosTecnico(item);

            if (result > 0)
            {
                try
                {
                    string nombreCompleto = $"{item.cNombre} {item.cPrimerApellido} {item.cSegundoApellido}".Trim();
                    string subject = "Bienvenido al Sistema REDABI";
                    string body = $@"
                        <div style='font-family: Arial, sans-serif; color: #333; max-width: 600px; margin: 0 auto; border: 1px solid #eee; padding: 20px; border-radius: 10px;'>
                            <h2 style='color: #2c3e50; border-bottom: 2px solid #27ae60; padding-bottom: 10px;'>¡Bienvenido a REDABI!</h2>
                            <p>Hola <strong>{nombreCompleto}</strong>,</p>
                            <p>Tu cuenta ha sido creada exitosamente para el sistema <strong>REDABI</strong>.</p>
                            <div style='background-color: #f9f9f9; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                                <p style='margin: 0;'><strong>Tus credenciales de acceso:</strong></p>
                                <p style='margin: 10px 0 5px 0;'><strong>Servidor:</strong> https://app.example.com</p>
                                <p style='margin: 10px 0 5px 0;'><strong>Usuario:</strong> {item.cEmail}</p>
                                <p style='margin: 0;'><strong>Contraseña:</strong> {item.cCURP}</p>
                            </div>
                            <p>Puedes acceder al sistema utilizando el correo electrónico proporcionado y tu CURP como contraseña inicial.</p>
                            <p style='color: #7f8c8d; font-size: 0.9em; margin-top: 30px;'>Este es un correo automático, por favor no respondas a este mensaje.</p>
                            <p style='margin-top: 10px;'><strong>Soporte REDABI</strong></p>
                        </div>";

                    // Se envía de forma asíncrona sin bloquear el flujo principal (fire and forget)
                    _ = _emailService.EnviarCorreo(item.cEmail, subject, body);
                }
                catch (Exception)
                {
                    // No bloqueamos la creación del técnico si falla el envío del correo
                }
            }

            return result;
        }

        public async Task<bool> REDABI_Editar_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            string advertencia;
            REDABI.Utility.Validaciones.ValidarCURPCompleta(item.cCURP, out advertencia);

            return await _iREDABI_Repository.REDABI_Editar_V_DatosTecnico(item);
        }

        public async Task<bool> REDABI_ValidarTecnico(REDABI_TecnicoDTO item)
        {
            return await _iREDABI_Repository.REDABI_ValidarTecnico(item);
        }

        public async Task<bool> REDABI_Actualizar_EstatusTecnico(List<V_DatosTecnicoDTO> items)
        {
            foreach (var item in items)
            {
                var result = await _iREDABI_Repository.REDABI_Actualizar_EstatusTecnico(item);
                if (!result)
                    return false;
            }

            return true;
        }

        public async Task<bool> REDABI_DarDeBajaTecnico(REDABI_TecnicoDTO item)
        {
            return await _iREDABI_Repository.REDABI_DarDeBajaTecnico(item);
        }

        public async Task<bool> REDABI_ReincorporarTecnico(REDABI_TecnicoDTO item)
        {
            return await _iREDABI_Repository.REDABI_ReincorporarTecnico(item);
        }

        public async Task<List<REDABI_TecnicoEntidadMunicipioSecundarioDTO>?> REDABI_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico)
        {
            return await _iREDABI_Repository.REDABI_GetTecnicoEntidadesMunicipiosSecundarios(iCveTecnico);
        }

        public async Task<int> REDABI_InsertTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iREDABI_Repository.REDABI_InsertTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<bool> REDABI_UpdateTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iREDABI_Repository.REDABI_UpdateTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<bool> REDABI_DeleteTecnicoEntidadMunicipioSecundario(REDABI_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iREDABI_Repository.REDABI_DeleteTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<List<REDABI_Tecnico_UbicacionAdicionalDTO>> REDABI_Leer_Lista_UbicacionesAdicionales(int iCveTecnico)
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_UbicacionesAdicionales(iCveTecnico);
        }

        public async Task<bool> REDABI_Upsert_UbicacionAdicional(REDABI_Tecnico_UbicacionAdicionalDTO item)
        {
            return await _iREDABI_Repository.REDABI_Upsert_UbicacionAdicional(item);
        }

        public async Task<bool> REDABI_Eliminar_UbicacionAdicional(int iCveTecnicoUbicacion)
        {
            return await _iREDABI_Repository.REDABI_Eliminar_UbicacionAdicional(iCveTecnicoUbicacion);
        }

        public async Task<List<REDABI_CatSexoDTO>> REDABI_Leer_Lista_CatSexo()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatSexo();
        }

        public async Task<List<REDABI_CatGradoAcademicoDTO>> REDABI_Leer_Lista_CatGradoAcademico()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatGradoAcademico();
        }

        public async Task<List<REDABI_CatEstatusAcademicoDTO>> REDABI_Leer_Lista_CatEstatusAcademico()
        {
            return await _iREDABI_Repository.REDABI_Leer_Lista_CatEstatusAcademico();
        }

        public async Task<bool> REDABI_EnviarCorreoInscripcion(List<int> iCveTecnicos)
        {
            foreach (var id in iCveTecnicos)
            {
                var tecnico = await _iREDABI_Repository.Leer_V_DatosTecnico(id);
                if (tecnico != null)
                {
                    try
                    {
                        string nombreCompleto = $"{tecnico.cNombre} {tecnico.cPrimerApellido} {tecnico.cSegundoApellido}".Trim();
                        string subject = "Registro al Programa REDABI";
                        string body = $@"
                        <div style='font-family: Arial, sans-serif; color: #333; max-width: 600px; margin: 0 auto; border: 1px solid #eee; padding: 20px; border-radius: 10px;'>
                            <h2 style='color: #2c3e50; border-bottom: 2px solid #27ae60; padding-bottom: 10px;'>¡Inscripción Exitosa a REDABI!</h2>
                            <p>Hola <strong>{nombreCompleto}</strong>,</p>
                            <p>Te informamos que has sido inscrito exitosamente al programa <strong>REDABI</strong>.</p>
                            <div style='background-color: #f9f9f9; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                                <p style='margin: 0;'><strong>Tus credenciales de acceso:</strong></p>
                                <p style='margin: 10px 0 5px 0;'><strong>Servidor:</strong> https://app.example.com</p>
                                <p style='margin: 10px 0 5px 0;'><strong>Usuario:</strong> {tecnico.cEmail}</p>
                                <p style='margin: 0;'><strong>Contraseña:</strong> {tecnico.cCURP}</p>

                            </div>
                            <p>Tu correo electrónico institucional es tu nombre de usuario y tu CURP es tu contraseña inicial.</p>
                            <p>Te recomendamos cambiar tu contraseña al ingresar por primera vez.</p>
                            <p style='color: #7f8c8d; font-size: 0.9em; margin-top: 30px;'>Este es un correo automático, por favor no respondas a este mensaje.</p>
                            <p style='margin-top: 10px;'><strong>Atentamente,<br>Equipo REDABI</strong></p>
                        </div>";

                        _ = _emailService.EnviarCorreo(tecnico.cEmail, subject, body);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al enviar correo de inscripción a {tecnico.cEmail}: {ex.Message}");
                    }
                }
            }
            return true;
        }
    }
}

