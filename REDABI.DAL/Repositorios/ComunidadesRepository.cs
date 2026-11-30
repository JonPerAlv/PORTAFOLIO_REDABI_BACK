using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class ComunidadesRepository : IComunidadesRepository
    {
        public async Task<List<REDABI_ComunidadesMilperaDTO>> Lista(int? iCveTecnico = null, bool bActivo = true)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnico", iCveTecnico);
            parameters.Add("@bActivo", bActivo);
            var result = await connection.QueryAsync<REDABI_ComunidadesMilperaDTO>(
                "dbo.REDABI_Comunidades_Lista", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<REDABI_ComunidadesMilperaDTO?> Detalle(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", id);
            var item = await connection.QueryFirstOrDefaultAsync<REDABI_ComunidadesMilperaDTO>(
                "dbo.REDABI_Comunidades_Detalle", parameters, commandType: CommandType.StoredProcedure);

            return item;
        }

        public async Task<REDABI_ComunidadesMilperaDTO> Crear(REDABI_ComunidadesMilperaDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveTecnico", modelo.iCveTecnico);
            parameters.Add("@cNombreComunidad", modelo.cNombreComunidad);
            parameters.Add("@dFechaConstitucion", modelo.dFechaConstitucion);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@iCveEstatusOperacion", modelo.iCveEstatusOperacion);
            parameters.Add("@dSuperficieAproximada", modelo.dSuperficieAproximada);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@iCveUsuarioRegistro", modelo.iCveUsuarioRegistro);
            parameters.Add("@iCveProductor_Presi_T", modelo.iCveProductor_Presi_T);
            parameters.Add("@iCveProductor_Presi_S", modelo.iCveProductor_Presi_S);
            parameters.Add("@iCveProductor_Secr_T", modelo.iCveProductor_Secr_T);
            parameters.Add("@iCveProductor_Secr_S", modelo.iCveProductor_Secr_S);
            parameters.Add("@iCveProductor_Teso_T", modelo.iCveProductor_Teso_T);
            parameters.Add("@iCveProductor_Teso_S", modelo.iCveProductor_Teso_S);
            parameters.Add("@iCveProductor_Voc1_T", modelo.iCveProductor_Voc1_T);
            parameters.Add("@iCveProductor_Voc1_S", modelo.iCveProductor_Voc1_S);
            parameters.Add("@iCveProductor_Voc2_T", modelo.iCveProductor_Voc2_T);
            parameters.Add("@iCveProductor_Voc2_S", modelo.iCveProductor_Voc2_S);
            parameters.Add("@iCveProductor_Guardian", modelo.iCveProductor_Guardian);
            parameters.Add("@bComunidadCompleta", modelo.bComunidadCompleta);

            try
            {
                var spParams = new DynamicParameters(parameters);
                spParams.Add("@NombresLocales", modelo.cNombresLocales);
                spParams.Add("@iNumeroClasesLocales", modelo.iNumeroClasesLocales);
                spParams.Add("@iCveCultivoPredominante", modelo.iCveCultivoPredominante);
                spParams.Add("@iTotalProductoresParticipantes", modelo.iTotalProductoresParticipantes);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.REDABI_Comunidades_Crear", spParams, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    modelo.iCveComunidad = Convert.ToInt32(result.iCveComunidad);
                    modelo.cClaveComunidad = result.cClaveComunidad;
                }
            }
            catch (SqlException ex) when (ex.Number == 8144 || ex.Message.Contains("too many arguments"))
            {
                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.REDABI_Comunidades_Crear", parameters, commandType: CommandType.StoredProcedure);
                if (result != null)
                {
                    modelo.iCveComunidad = Convert.ToInt32(result.iCveComunidad);
                    modelo.cClaveComunidad = result.cClaveComunidad;
                }
            }

            return modelo;
        }

        public async Task<bool> Editar(REDABI_ComunidadesMilperaDTO modelo, string? ip = null, string? userAgent = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var permitParams = new DynamicParameters();
            permitParams.Add("@iCveComunidad", modelo.iCveComunidad);
            permitParams.Add("@cObjeto", "COMUNIDAD_DATOS");
            permitParams.Add("@iCveObjeto", modelo.iCveComunidad);
            var permitEdit = await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_PrimeraRevision_VerificarEdicionPermitida",
                permitParams,
                commandType: CommandType.StoredProcedure);
            if (!permitEdit)
                throw new InvalidOperationException("La comunidad está en revisión: la edición de datos generales está bloqueada.");
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@iCveTecnico", modelo.iCveTecnico);
            parameters.Add("@cNombreComunidad", modelo.cNombreComunidad);
            parameters.Add("@dFechaConstitucion", modelo.dFechaConstitucion);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@iCveEstatusOperacion", modelo.iCveEstatusOperacion);
            parameters.Add("@dSuperficieAproximada", modelo.dSuperficieAproximada);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@iCveProductor_Presi_T", modelo.iCveProductor_Presi_T);
            parameters.Add("@iCveProductor_Presi_S", modelo.iCveProductor_Presi_S);
            parameters.Add("@iCveProductor_Secr_T", modelo.iCveProductor_Secr_T);
            parameters.Add("@iCveProductor_Secr_S", modelo.iCveProductor_Secr_S);
            parameters.Add("@iCveProductor_Teso_T", modelo.iCveProductor_Teso_T);
            parameters.Add("@iCveProductor_Teso_S", modelo.iCveProductor_Teso_S);
            parameters.Add("@iCveProductor_Voc1_T", modelo.iCveProductor_Voc1_T);
            parameters.Add("@iCveProductor_Voc1_S", modelo.iCveProductor_Voc1_S);
            parameters.Add("@iCveProductor_Voc2_T", modelo.iCveProductor_Voc2_T);
            parameters.Add("@iCveProductor_Voc2_S", modelo.iCveProductor_Voc2_S);
            parameters.Add("@iCveProductor_Guardian", modelo.iCveProductor_Guardian);
            parameters.Add("@bComunidadCompleta", modelo.bComunidadCompleta);
            parameters.Add("@iCveUsuario", modelo.iCveUsuarioRegistro);
            parameters.Add("@cIP", ip);
            parameters.Add("@cUserAgent", userAgent);

            try
            {
                var spParams = new DynamicParameters(parameters);
                spParams.Add("@NombresLocales", modelo.cNombresLocales);
                spParams.Add("@iNumeroClasesLocales", modelo.iNumeroClasesLocales);
                spParams.Add("@iCveCultivoPredominante", modelo.iCveCultivoPredominante);
                spParams.Add("@iTotalProductoresParticipantes", modelo.iTotalProductoresParticipantes);

                await connection.ExecuteAsync("dbo.REDABI_Comunidades_Editar", spParams, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 8144 || ex.Message.Contains("too many arguments"))
            {
                await connection.ExecuteAsync("dbo.REDABI_Comunidades_Editar", parameters, commandType: CommandType.StoredProcedure);
            }

            return true;
        }

        public async Task<bool> Eliminar(int id, int? idUsuario = null, string? ip = null, string? userAgent = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", id);
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@cIP", ip);
            parameters.Add("@cUserAgent", userAgent);
            await connection.ExecuteAsync(
                "dbo.REDABI_Comunidades_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Reactivar(int id, int? idUsuario = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", id);
            parameters.Add("@iCveUsuario", idUsuario ?? 1);
            await connection.ExecuteAsync(
                "dbo.REDABI_Comunidades_Reactivar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<REDABI_ComunidadCaracteristicasDTO> ObtenerCaracteristicas(int idComunidad)
        {
            var result = new REDABI_ComunidadCaracteristicasDTO();
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", idComunidad);

            using (var multi = await connection.QueryMultipleAsync("dbo.REDABI_Comunidad_Caracteristicas_Get", parameters, commandType: CommandType.StoredProcedure))
            {
                result.dSuperficieTotal = await multi.ReadSingleOrDefaultAsync<decimal>();
                result.NombresLocales = (await multi.ReadAsync<string>()).AsList();
                result.iNumeroClasesLocales = result.NombresLocales.Count;
                result.SistemasCultivo = (await multi.ReadAsync<SistemaCultivoDistribucionDTO>()).AsList();
            }

            return result;
        }

        public async Task<string> ObtenerSiguienteClave(int entidad, int municipio, string localidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var cleanLocalidad = "0000";
            if (!string.IsNullOrWhiteSpace(localidad) && int.TryParse(localidad, out _))
            {
                cleanLocalidad = localidad.Trim().PadLeft(4, '0');
            }
            else if (!string.IsNullOrWhiteSpace(localidad) && localidad.Length <= 4)
            {
                cleanLocalidad = localidad.Trim().PadLeft(4, '0');
            }

            var prefijo = $"CM-{entidad:D2}-{municipio:D3}-{cleanLocalidad}-";
            var parameters = new DynamicParameters();
            parameters.Add("@cPrefijo", prefijo);
            var nextConsecutivo = await connection.QueryFirstOrDefaultAsync<int>(
                "dbo.SP_REDABI_Comunidades_GenerarSiguienteClave", parameters, commandType: CommandType.StoredProcedure);
            return $"{prefijo}{nextConsecutivo:D2}";
        }

        public async Task<bool> MarcarExpedienteCompleto(int iCveComunidad, bool bCompleto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@bCompleto", bCompleto);
            var result = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_Comunidad_Expediente_MarcarCompleto", parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<REDABI_CM_ANEXO_V_ACTA_INTEGRACION_DTO?> ObtieneDatosAnexoV(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_V_ACTA_INTEGRACION_DTO>(
                "[dbo].[REDABI_Leer_Datos_Anexo_V]", parameters, commandType: CommandType.StoredProcedure);
        }
        

        public async Task<REDABI_CM_ANEXO_V_COMITE_DTO?> ObtieneDatosComiteAnexoV(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_V_COMITE_DTO>(
                "[dbo].[REDABI_Leer_Comite_Anexo_V]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_CM_ANEXO_III_VALIDACION_TERRITORIAL_PARCELA_DTO?> ObtieneDatosAnexoIII(int iCveParcela)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParecela", iCveParcela);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_III_VALIDACION_TERRITORIAL_PARCELA_DTO>(
                "[dbo].[REDABI_Leer_Datos_Anexo_III]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO?> ObtieneDatosAnexoVII(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO>(
                "[dbo].[REDABI_Leer_Datos_Anexo_VII]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> GuardarAnexoVII(REDABI_CM_ANEXO_VII_CONVENIO_MILPATECA_DTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cFolioConvenio", modelo.cFolioConvenio);
            parameters.Add("@dFechaConvenio", modelo.dFechaConvenio);
            parameters.Add("@cRepresentanteEstatal", modelo.cRepresentanteEstatal);
            parameters.Add("@cOficioAcreditacion", modelo.cOficioAcreditacion);
            parameters.Add("@cDomicilioNotificaciones", modelo.cDomicilioNotificaciones);
            parameters.Add("@dMontoSubsidio", modelo.dMontoSubsidio);
            parameters.Add("@cMontoSubsidioLetra", modelo.cMontoSubsidioLetra);
            parameters.Add("@cBanco", modelo.cBanco);
            parameters.Add("@cClabeInterbancaria", modelo.cClabeInterbancaria);

            var res = await connection.ExecuteScalarAsync<int>(
                "[dbo].[REDABI_Guardar_Anexo_VII]", parameters, commandType: CommandType.StoredProcedure);
            return res > 0;
        }

        public async Task<List<REDABI_ParcelaProductorComunidadDTO>> ObtenerParcelasProductoresComunidad(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);

            var result = await connection.QueryAsync<REDABI_ParcelaProductorComunidadDTO>(
                "dbo.SP_REDABI_Comunidad_ParcelasProductores_Listar",
                parameters,
                commandType: CommandType.StoredProcedure);
            return result.AsList();
        }


        public async Task<REDABI_CM_ANEXO_II?> ObtieneDatosAnexoII(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_II>(
                "[dbo].[REDABI_Leer_Datos_Anexo_II]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_CM_ANEXO_XVII?> ObtieneDatosAnexoXVII(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_XVII>(
                "[dbo].[REDABI_Leer_Datos_Anexo_XVII]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_CM_ANEXO_XVIII?> ObtieneDatosAnexoXVIII(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_XVIII>(
                "[dbo].[REDABI_Leer_Datos_Anexo_XVIII]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_CM_ANEXO_XVIII?> ObtieneDatosAnexoVII121Pages(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            return await connection.QueryFirstOrDefaultAsync<REDABI_CM_ANEXO_XVIII>(
                "[dbo].[REDABI_Leer_Datos_Anexo_VII_121_Pages]", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> TransferirComunidad(REDABI_TransferirComunidadDTO dto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", dto.iCveComunidad);
            parameters.Add("@iCveTecnicoDestino", dto.iCveTecnicoDestino);
            parameters.Add("@iCveUsuario", dto.iCveUsuarioCambio);
            parameters.Add("@cMotivo", dto.cMotivo?.Trim() ?? string.Empty);

            await connection.ExecuteAsync(
                "dbo.REDABI_SP_TransferirComunidad",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return true;
        }
    
        public async Task<REDABI_ElegibilidadTarjetaDTO> ValidarElegibilidadTarjeta(int iCveComunidad)
        {
            var res = new REDABI_ElegibilidadTarjetaDTO();
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Comunidades_ValidarElegibilidadTarjeta",
                parameters,
                commandType: CommandType.StoredProcedure);

            var com = await multi.ReadFirstOrDefaultAsync<RawComunidadElegibilidadDTO>();
            var comiteProds = (await multi.ReadAsync<RawComiteProdDTO>()).ToList();
            var comiteDocs = (await multi.ReadAsync<RawDocDTO>()).ToList();
            var productores = (await multi.ReadAsync<RawProductorSaderDTO>()).ToList();
            var parcelas = (await multi.ReadAsync<RawParcelaDTO>()).ToList();
            var docsProds = (await multi.ReadAsync<RawDocDTO>()).ToList();

            if (com == null)
            {
                res.Comunidad.Faltantes.Add("La comunidad no existe");
                return res;
            }

            res.Comunidad.iCveComunidad = com.iCveComunidad;
            res.Comunidad.cNombreComunidad = com.cNombreComunidad ?? string.Empty;
            res.Comunidad.cClaveComunidad = com.cClaveComunidad ?? string.Empty;
            res.Comunidad.bActiva = com.bActivo == true;
            res.Comunidad.bTieneAnexoV = com.iCountAnexoV > 0;
            res.Comunidad.bTieneAnexoVII = com.iCountAnexoVII > 0;

            if (!res.Comunidad.bActiva) res.Comunidad.Faltantes.Add("Comunidad inactiva");
            if (!res.Comunidad.bTieneAnexoV) res.Comunidad.Faltantes.Add("Falta Anexo V (Acta de Conformación)");
            if (!res.Comunidad.bTieneAnexoVII) res.Comunidad.Faltantes.Add("Falta Anexo VII (Convenio de Concertación)");
            // Sin la meta de la sección 1 no se puede medir el padrón: no es elegible (igual que la primera revisión).
            bool tieneMeta = com.iTotalProductoresParticipantes > 0;
            if (!tieneMeta) res.Comunidad.Faltantes.Add("Falta capturar el número de productores participantes (sección 1)");
            res.Comunidad.bCumple = res.Comunidad.bActiva && res.Comunidad.bTieneAnexoV && res.Comunidad.bTieneAnexoVII && tieneMeta;

            res.iTotalProductoresParticipantes = com.iTotalProductoresParticipantes;
            int? idPresi = com.iCveProductor_Presi_T;
            int? idTeso = com.iCveProductor_Teso_T;

            // 2. Consultar Presidente y Tesorero
            res.Presidente.cCargo = "Presidente Propietario";
            res.Tesorero.cCargo = "Tesorero Propietario";

            void EvaluarTitular(ElegibilidadComiteTitularDTO target, int? prodId)
            {
                if (!prodId.HasValue || prodId.Value <= 0)
                {
                    target.bAsignado = false;
                    target.Faltantes.Add("No asignado en la comunidad");
                    target.bCumple = false;
                    return;
                }

                target.iCveProductor = prodId.Value;
                target.bAsignado = true;
                var prod = comiteProds.FirstOrDefault(p => p.iCveProductor == prodId.Value);
                if (prod == null)
                {
                    target.Faltantes.Add("Productor no encontrado");
                    target.bCumple = false;
                    return;
                }

                target.cNombreCompleto = $"{prod.cNombre} {prod.cPrimerApellido} {prod.cSegundoApellido}".Trim();
                target.cCURP = prod.cCURP ?? string.Empty;
                target.cTelefonoMovil = prod.cTelefonoMovil ?? string.Empty;
                target.cEmail = prod.cEmail ?? string.Empty;
                target.cDomicilio = prod.cDomicilio ?? string.Empty;
                target.cNumero = prod.cNumero ?? string.Empty;
                target.iCP = prod.iCP;

                target.bTieneNombre = !string.IsNullOrWhiteSpace(prod.cNombre) && !string.IsNullOrWhiteSpace(prod.cPrimerApellido);
                target.bTieneTelefono = !string.IsNullOrWhiteSpace(target.cTelefonoMovil) && System.Text.RegularExpressions.Regex.IsMatch(target.cTelefonoMovil.Trim(), @"^\d{10}$");
                target.bTieneEmail = !string.IsNullOrWhiteSpace(target.cEmail) && System.Text.RegularExpressions.Regex.IsMatch(target.cEmail.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                target.bTieneDomicilio = !string.IsNullOrWhiteSpace(target.cDomicilio);
                target.bTieneNumero = !string.IsNullOrWhiteSpace(target.cNumero);
                target.bTieneCP = target.iCP.HasValue && target.iCP.Value > 0 && target.iCP.ToString().Length == 5;

                var prodDocs = comiteDocs.Where(d => d.iCveProductor == prodId.Value).Select(d => d.iCveTipoDocumento).ToList();
                target.bTieneINE = prodDocs.Contains(1);
                target.bTieneCURPDoc = prodDocs.Contains(2);
                target.bTieneComprobanteDomicilio = prodDocs.Contains(3);

                if (!target.bTieneNombre) target.Faltantes.Add("Nombre y primer apellido");
                if (!target.bTieneTelefono) target.Faltantes.Add("Teléfono móvil (10 dígitos)");
                if (!target.bTieneEmail) target.Faltantes.Add("Correo electrónico válido");
                if (!target.bTieneDomicilio) target.Faltantes.Add("Domicilio (calle)");
                if (!target.bTieneNumero) target.Faltantes.Add("Número exterior/interior");
                if (!target.bTieneCP) target.Faltantes.Add("Código Postal (5 dígitos)");
                if (!target.bTieneINE) target.Faltantes.Add("PDF de INE vigente (Tipo 1)");
                if (!target.bTieneCURPDoc) target.Faltantes.Add("PDF de CURP vigente (Tipo 2)");
                if (!target.bTieneComprobanteDomicilio) target.Faltantes.Add("PDF de Comprobante de Domicilio vigente (Tipo 3)");

                // Igual que la primera revisión (REDABI_fn_PrimeraRevision_Requisitos): el titular debe ser
                // productor activo de esta comunidad, no de otra ni dado de baja.
                bool deLaComunidad = productores.Any(p => p.iCveProductor == prodId.Value && p.bActivo == true);
                if (!deLaComunidad) target.Faltantes.Add("No es productor activo de esta comunidad");

                target.bCumple = deLaComunidad && target.bTieneNombre && target.bTieneTelefono && target.bTieneEmail &&
                                 target.bTieneDomicilio && target.bTieneNumero && target.bTieneCP &&
                                 target.bTieneINE && target.bTieneCURPDoc && target.bTieneComprobanteDomicilio;
            }

            EvaluarTitular(res.Presidente, idPresi);
            EvaluarTitular(res.Tesorero, idTeso);

            // 3. Consultar Productores Padrón SADER
            res.iTotalProductoresRegistrados = productores.Count;
            int validosSader = 0;

            var curpRegex = new System.Text.RegularExpressions.Regex(@"^[A-Z]{4}\d{6}[HM][A-Z]{2}[B-DF-HJ-NP-TV-Z]{3}[A-Z0-9]\d$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (var p in productores)
            {
                int idProd = p.iCveProductor;
                var det = new ElegibilidadProductorDetalleDTO
                {
                    iCveProductor = idProd,
                    cNombreCompleto = $"{p.cNombre} {p.cPrimerApellido} {p.cSegundoApellido}".Trim(),
                    cCURP = (p.cCURP ?? string.Empty).Trim().ToUpper(),
                    bActivo = p.bActivo == true
                };

                det.bNombreValido = !string.IsNullOrWhiteSpace(p.cNombre) && !string.IsNullOrWhiteSpace(p.cPrimerApellido);
                det.bCurpValida = !string.IsNullOrWhiteSpace(det.cCURP) && det.cCURP.Length == 18 && curpRegex.IsMatch(det.cCURP);
                // Municipio y localidad deben existir en catálogo (definición acordada de padrón), no solo venir llenos.
                det.bUbicacionCatalogo = p.iCveMunicipio.HasValue && p.iCveMunicipio.Value > 0 && !string.IsNullOrWhiteSpace(p.cLocalidad)
                                         && p.bMunicipioCatalogo == true && p.bLocalidadCatalogo == true;

                var parcelasProd = parcelas.Where(pa => pa.iCveProductor == idProd).ToList();
                decimal supTotal = 0m;
                foreach (var pa in parcelasProd)
                {
                    if (pa.dSuperficie.HasValue)
                    {
                        supTotal += pa.dSuperficie.Value;
                    }
                }

                det.bParcelaActiva = parcelasProd.Count > 0 && parcelasProd.Any(pa => pa.dSuperficie.HasValue && pa.dSuperficie.Value > 0);
                det.dSuperficieTotal = supTotal;
                det.bSuperficieValida = det.bParcelaActiva && supTotal <= 5.0000m;

                bool coordsMexico = false;
                bool coordsNoZocalo = false;

                if (parcelasProd.Count > 0)
                {
                    coordsMexico = parcelasProd.All(pa =>
                    {
                        if (!pa.dLatitud.HasValue || !pa.dLongitud.HasValue) return false;
                        double lat = Convert.ToDouble(pa.dLatitud.Value);
                        double lon = Convert.ToDouble(pa.dLongitud.Value);
                        // Rectángulo acordado (NOTAS-ESQUEMA, 2026-10-15), el mismo que usa la primera revisión.
                        return lat >= 14.5 && lat <= 32.72 && lon >= -118.5 && lon <= -86.7;
                    });

                    coordsNoZocalo = parcelasProd.All(pa =>
                    {
                        if (!pa.dLatitud.HasValue || !pa.dLongitud.HasValue) return false;
                        double lat = Convert.ToDouble(pa.dLatitud.Value);
                        double lon = Convert.ToDouble(pa.dLongitud.Value);
                        bool esCero = Math.Abs(lat) < 0.0001 && Math.Abs(lon) < 0.0001;
                        bool esZocalo = Math.Abs(lat - 19.4326077) < 0.001 && Math.Abs(lon - (-99.133208)) < 0.001;
                        return !esCero && !esZocalo;
                    });
                }

                det.bCoordenadasEnMexico = coordsMexico;
                det.bCoordenadaNoDefault = coordsNoZocalo;

                var docsP = docsProds.Where(d => d.iCveProductor == idProd).Select(d => d.iCveTipoDocumento).ToList();
                det.bTieneINE = docsP.Contains(1);
                det.bTieneCURPDoc = docsP.Contains(2);

                if (!det.bActivo) det.Faltantes.Add("Inactivo");
                if (!det.bNombreValido) det.Faltantes.Add("Nombre o primer apellido");
                if (!det.bCurpValida) det.Faltantes.Add("CURP inválida (18 caracteres oficiales)");
                if (!det.bUbicacionCatalogo) det.Faltantes.Add("Municipio / Localidad de catálogo");
                if (!det.bParcelaActiva) det.Faltantes.Add("Sin parcela activa con sup > 0");
                if (supTotal > 5.0m) det.Faltantes.Add($"Superficie excede 5 ha ({supTotal.ToString("0.00")} ha)");
                if (!det.bCoordenadasEnMexico) det.Faltantes.Add("Coordenadas fuera de México");
                if (!det.bCoordenadaNoDefault) det.Faltantes.Add("Coordenada por defecto (Zócalo CDMX)");
                if (!det.bTieneINE) det.Faltantes.Add("Falta PDF de INE vigente");
                if (!det.bTieneCURPDoc) det.Faltantes.Add("Falta PDF de CURP vigente");

                det.bCumpleSader = det.bActivo && det.bNombreValido && det.bCurpValida &&
                                   det.bUbicacionCatalogo && det.bParcelaActiva && det.bSuperficieValida &&
                                   det.bCoordenadasEnMexico && det.bCoordenadaNoDefault &&
                                   det.bTieneINE && det.bTieneCURPDoc;

                if (det.bCumpleSader) validosSader++;
                res.Productores.Add(det);
            }

            res.iProductoresSaderCumplen = validosSader;

            bool cumpleProductoresMeta = res.iTotalProductoresParticipantes > 0
                && validosSader >= res.iTotalProductoresParticipantes;

            res.bComunidadElegible = res.Comunidad.bCumple && 
                                     res.Presidente.bCumple && 
                                     res.Tesorero.bCumple && 
                                     cumpleProductoresMeta;

            return res;
        }

        public async Task<bool> GuardarDatosComiteTitular(REDABI_GuardarComiteTitularDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            // Mismo titular del cargo = solo se guardan sus datos: candado PRODUCTOR_DATOS (abierto mientras no cumpla).
            // Otro productor = cambio de designación: candado propio COMUNIDAD_TITULARES (PRIMERA_REVISION_30).
            var comParams = new DynamicParameters();
            comParams.Add("@iCveComunidad", modelo.iCveComunidad);
            int? titularActual;
            using (var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Comunidades_ValidarElegibilidadTarjeta",
                comParams,
                commandType: CommandType.StoredProcedure))
            {
                var com = await multi.ReadFirstOrDefaultAsync<RawComunidadElegibilidadDTO>();
                var cargo = (modelo.cCargo ?? string.Empty).Trim().ToUpperInvariant();
                titularActual = cargo == "PRESIDENTE" ? com?.iCveProductor_Presi_T
                              : cargo == "TESORERO" ? com?.iCveProductor_Teso_T
                              : null;
            }
            bool mismoTitular = titularActual.HasValue && titularActual.Value == modelo.iCveProductor;

            var permitParams = new DynamicParameters();
            permitParams.Add("@iCveComunidad", modelo.iCveComunidad);
            permitParams.Add("@cObjeto", mismoTitular ? "PRODUCTOR_DATOS" : "COMUNIDAD_TITULARES");
            permitParams.Add("@iCveObjeto", mismoTitular ? modelo.iCveProductor : modelo.iCveComunidad);
            var permitTitular = await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_PrimeraRevision_VerificarEdicionPermitida",
                permitParams,
                commandType: CommandType.StoredProcedure);
            if (!permitTitular)
                throw new InvalidOperationException("La comunidad está en revisión: la modificación del comité titular está bloqueada.");

            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@iCveProductor", modelo.iCveProductor);
            parameters.Add("@cCargo", modelo.cCargo);
            parameters.Add("@cNombre", modelo.cNombre);
            parameters.Add("@cPrimerApellido", modelo.cPrimerApellido);
            parameters.Add("@cSegundoApellido", modelo.cSegundoApellido);
            parameters.Add("@cTelefonoMovil", modelo.cTelefonoMovil);
            parameters.Add("@cEmail", modelo.cEmail);
            parameters.Add("@cDomicilio", modelo.cDomicilio);
            parameters.Add("@cNumero", modelo.cNumero);
            parameters.Add("@iCP", modelo.iCP);
            parameters.Add("@iCveUsuarioModifico", modelo.iCveUsuarioModifico);

            var resultado = await connection.QueryFirstOrDefaultAsync<int>(
                "dbo.REDABI_Comunidades_GuardarComiteTitular",
                parameters,
                commandType: CommandType.StoredProcedure);

            return resultado == 1;
        }

        public async Task<List<REDABI_SembrandoVidaProductorDTO>> ListaSembrandoVida(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            var result = await connection.QueryAsync<REDABI_SembrandoVidaProductorDTO>(
                "dbo.REDABI_Comunidad_SembrandoVida_Productores", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        /// <summary>
        /// Firma la declaración: el SP marca el programa 7 a los ids recibidos, se lo quita al resto de
        /// productores activos de la comunidad y guarda fecha y usuario, todo en una transacción.
        /// Los ids viajan separados por coma porque la base no tiene tipo tabla para listas de enteros.
        /// </summary>
        public async Task<bool> DeclararSembrandoVida(int iCveComunidad, int iCveUsuario, List<int> iCveProductoresSembrandoVida)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cProductoresSV", string.Join(",", iCveProductoresSembrandoVida ?? new List<int>()));
            var filas = await connection.ExecuteScalarAsync<int>(
                "dbo.REDABI_Comunidad_SembrandoVida_Declarar", parameters, commandType: CommandType.StoredProcedure);
            return filas > 0;
        }

        /// <summary>
        /// Declara "Sí es de Sembrando Vida" a un productor de la lista PSV; el SP desactiva su carta activa.
        /// </summary>
        public async Task<bool> DeclararSiSembrandoVida(int iCveProductor, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            parameters.Add("@iCveUsuario", iCveUsuario);
            var resultado = await connection.ExecuteScalarAsync<int?>(
                "dbo.REDABI_SembrandoVida_DeclararSi", parameters, commandType: CommandType.StoredProcedure);
            return resultado == 1;
        }

        public async Task<List<REDABI_SembrandoVida_CartaListaDTO>> ObtenerCartasSembrandoVidaLista(int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", iCveUsuario);
            var result = await connection.QueryAsync<REDABI_SembrandoVida_CartaListaDTO>(
                "dbo.REDABI_SembrandoVida_Cartas_Lista", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<REDABI_SembrandoVida_CartaDatosDTO>> ObtenerCartasSembrandoVidaDatos(int iCveUsuario, List<int> iCveProductores)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cIdsProductores", string.Join(",", iCveProductores ?? new List<int>()));
            var result = await connection.QueryAsync<REDABI_SembrandoVida_CartaDatosDTO>(
                "dbo.REDABI_SembrandoVida_Cartas_Datos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        private class RawComunidadElegibilidadDTO
        {
            public int iCveComunidad { get; set; }
            public string cNombreComunidad { get; set; }
            public string cClaveComunidad { get; set; }
            public bool? bActivo { get; set; }
            public int iTotalProductoresParticipantes { get; set; }
            public int? iCveProductor_Presi_T { get; set; }
            public int? iCveProductor_Teso_T { get; set; }
            public int iCountAnexoV { get; set; }
            public int iCountAnexoVII { get; set; }
        }

        private class RawComiteProdDTO
        {
            public int iCveProductor { get; set; }
            public string cNombre { get; set; }
            public string cPrimerApellido { get; set; }
            public string cSegundoApellido { get; set; }
            public string cCURP { get; set; }
            public string cTelefonoMovil { get; set; }
            public string cEmail { get; set; }
            public string cDomicilio { get; set; }
            public string cNumero { get; set; }
            public int? iCP { get; set; }
            public bool? bActivo { get; set; }
        }

        private class RawDocDTO
        {
            public int iCveProductor { get; set; }
            public int iCveTipoDocumento { get; set; }
        }

        private class RawProductorSaderDTO
        {
            public int iCveProductor { get; set; }
            public string cNombre { get; set; }
            public string cPrimerApellido { get; set; }
            public string cSegundoApellido { get; set; }
            public string cCURP { get; set; }
            public int? iCveMunicipio { get; set; }
            public string cLocalidad { get; set; }
            public bool? bActivo { get; set; }
            public bool? bMunicipioCatalogo { get; set; }
            public bool? bLocalidadCatalogo { get; set; }
        }

        private class RawParcelaDTO
        {
            public int iCveParcela { get; set; }
            public int iCveProductor { get; set; }
            public decimal? dSuperficie { get; set; }
            public decimal? dLatitud { get; set; }
            public decimal? dLongitud { get; set; }
            public bool? bActivo { get; set; }
        }
    }
}
