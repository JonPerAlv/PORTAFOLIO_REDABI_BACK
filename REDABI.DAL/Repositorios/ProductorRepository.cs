using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class ProductorRepository : IProductorRepository
    {
        public async Task<List<REDABI_ProductorDTO>> Lista(int? iCveTecnico = null, int? iCveComunidad = null, bool bActivo = true)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnico", iCveTecnico);
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@bActivo", bActivo);
            var result = await connection.QueryAsync<REDABI_ProductorDTO>(
                "dbo.REDABI_Productores_Lista", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<int> GuardarProductor(REDABI_ProductorDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            if (modelo.iCveProductor > 0)
            {
                var permitParams = new DynamicParameters();
                permitParams.Add("@iCveComunidad", (int?)null);
                permitParams.Add("@cObjeto", "PRODUCTOR_DATOS");
                permitParams.Add("@iCveObjeto", modelo.iCveProductor);
                var permitProd = await connection.ExecuteScalarAsync<bool>(
                    "dbo.REDABI_PrimeraRevision_VerificarEdicionPermitida",
                    permitParams,
                    commandType: CommandType.StoredProcedure);
                if (!permitProd)
                    throw new InvalidOperationException("La comunidad está en revisión: la edición de datos de integrantes del comité titular está bloqueada.");
            }
            var iCveTecnico = await connection.QueryFirstOrDefaultAsync<int>(
                "dbo.SP_REDABI_Comunidades_ObtenerTecnico",
                new { modelo.iCveComunidad },
                commandType: CommandType.StoredProcedure);

            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", modelo.iCveProductor);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad > 0 ? modelo.iCveComunidad : (int?)null);
            parameters.Add("@cCURP", modelo.cCURP);
            parameters.Add("@cNombre", modelo.cNombre);
            parameters.Add("@cPrimerApellido", modelo.cPrimerApellido);
            parameters.Add("@cSegundoApellido", modelo.cSegundoApellido);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa > 0 ? modelo.iCveEntidadFederativa : (int?)null);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio > 0 ? modelo.iCveMunicipio : (int?)null);
            parameters.Add("@cLocalidad", string.IsNullOrWhiteSpace(modelo.cLocalidad) ? null : modelo.cLocalidad.Trim());
            
            // Teléfono: NUNCA enviar "" (cadena vacía) porque borra el teléfono previo en la base de datos
            string? telMovilLimpio = string.IsNullOrWhiteSpace(modelo.cTelefonoMovil) ? null : modelo.cTelefonoMovil.Trim();
            parameters.Add("@cTelefonoMovil", telMovilLimpio);

            string? emailLimpio = string.IsNullOrWhiteSpace(modelo.cEmail) ? null : modelo.cEmail.Trim();
            parameters.Add("@cEmail", emailLimpio);

            parameters.Add("@dFechaIngreso", modelo.dFechaIngreso != default ? modelo.dFechaIngreso : (DateTime?)null);

            // Consistencia y no pisado de Pueblo y Lengua Indígena:
            // Si el DTO trae iCvePuebloIndigena > 0, bPuebloIndigena DEBE ser true. Si no se especificó (null), se envía null para que el SP no lo sobreescriba.
            bool? puebloIndigena = modelo.bPuebloIndigena;
            if (modelo.iCvePuebloIndigena.HasValue && modelo.iCvePuebloIndigena.Value > 0)
            {
                puebloIndigena = true;
            }
            parameters.Add("@bPuebloIndigena", puebloIndigena);
            parameters.Add("@iCvePuebloIndigena", modelo.iCvePuebloIndigena > 0 ? modelo.iCvePuebloIndigena : (int?)null);

            bool? hablaLengua = modelo.bHablaLengua;
            if (modelo.iCveLenguaIndigena.HasValue && modelo.iCveLenguaIndigena.Value > 0)
            {
                hablaLengua = true;
            }
            parameters.Add("@bHablaLengua", hablaLengua);
            parameters.Add("@iCveLenguaIndigena", modelo.iCveLenguaIndigena > 0 ? modelo.iCveLenguaIndigena : (int?)null);

            parameters.Add("@bDatosVerificados", modelo.bDatosVerificados);
            parameters.Add("@iCveTecnico", iCveTecnico);
            parameters.Add("@iCveUsuario", modelo.iCveUsuarioRegistro);
            
            // Cadenas de identificación y domicilio con sanitización de vacíos a null:
            parameters.Add("@cNumIdentificacion", string.IsNullOrWhiteSpace(modelo.cNumIdentificacion) ? null : modelo.cNumIdentificacion.Trim());
            parameters.Add("@cDomicilio", string.IsNullOrWhiteSpace(modelo.cDomicilio) ? null : modelo.cDomicilio.Trim());
            parameters.Add("@dFechaSolicitud", modelo.dFechaSolicitud);
            parameters.Add("@dFechaCarta", modelo.dFechaCarta);

            parameters.Add("@cNumero", string.IsNullOrWhiteSpace(modelo.cNumero) ? null : modelo.cNumero.Trim());
            parameters.Add("@iCP", modelo.iCP > 0 ? modelo.iCP : (int?)null);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_GuardarProductor", parameters, commandType: CommandType.StoredProcedure);
            return result?.iCveProductor != null ? Convert.ToInt32(result.iCveProductor) : 0;
        }

        public async Task<bool> EliminarProductor(int iCveProductor, int iCveUsuarioBaja, string? cMotivo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@iCveUsuarioBaja", iCveUsuarioBaja);
            parameters.Add("@cMotivo", cMotivo);
            var result = await connection.ExecuteAsync(
                "dbo.REDABI_EliminarProductor", parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<bool> ReincorporarProductor(int iCveProductor, int iCveUsuario, string cMotivo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cMotivo", cMotivo);
            var result = await connection.ExecuteAsync(
                "dbo.REDABI_ReincorporarProductor", parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<List<REDABI_PeriodosCapturaDTO>> ListaPeriodos()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryAsync<REDABI_PeriodosCapturaDTO>(
                "dbo.REDABI_PeriodosCaptura_Lista", commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<bool> GestionarPeriodo(REDABI_PeriodosCapturaDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCvePeriodo", modelo.iCvePeriodo);
            parameters.Add("@cDescPeriodo", modelo.cDescPeriodo);
            parameters.Add("@dFechaInicio", modelo.dFechaInicio);
            parameters.Add("@dFechaFin", modelo.dFechaFin);
            parameters.Add("@bActivo", modelo.bActivo);
            parameters.Add("@iCveUsuarioRegistro", modelo.iCveUsuarioRegistro);

            await connection.ExecuteAsync(
                "dbo.REDABI_PeriodosCaptura_Gestionar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> EsPeriodoCapturaValido()
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "dbo.REDABI_PeriodosCaptura_Validar", commandType: CommandType.StoredProcedure);
            return result == 1;
        }

        public async Task<bool> MigrarProductores(int iCveTecnicoOrigen, int iCveTecnicoDestino, int iCveUsuario, string motivo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnicoOrigen", iCveTecnicoOrigen);
            parameters.Add("@iCveTecnicoDestino", iCveTecnicoDestino);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cMotivo", motivo);
            await connection.ExecuteAsync(
                "dbo.REDABI_Productores_Migrar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<int> ObtenerConteoProductoresPorTecnico(int iCveTecnico)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnico", iCveTecnico);
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "dbo.REDABI_Productores_ConteoPorTecnico", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<int> AsignarFolioAnexo(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@iFolioGenerado", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await connection.ExecuteAsync(
                "dbo.REDABI_Productor_AsignarFolioAnexo", parameters, commandType: CommandType.StoredProcedure);
            return parameters.Get<int>("@iFolioGenerado");
        }

        public async Task<REDABI_ProductorDTO?> ObtenerPorId(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            return await connection.QueryFirstOrDefaultAsync<REDABI_ProductorDTO>(
                "dbo.REDABI_Productor_ObtenerPorId", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> MarcarExpedienteCompleto(int iCveProductor, bool bCompleto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@bCompleto", bCompleto);
            var result = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_Productor_Expediente_MarcarCompleto", parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }
    }
}
