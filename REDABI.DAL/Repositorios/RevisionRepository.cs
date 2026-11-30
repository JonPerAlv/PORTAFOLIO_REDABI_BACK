using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class RevisionRepository : IRevisionRepository
    {
        public async Task<REDABI_RevisionListaDTO> ObtenerLista(int idUsuario, string? cPestana, int? idEntidad, int? idMunicipio, int? idTecnico, int? idZona, int? idRevisor, string? cBusqueda, int iPagina, int iTamPagina)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@cPestana", cPestana);
            parameters.Add("@iCveEntidadFederativa", idEntidad);
            parameters.Add("@iCveMunicipio", idMunicipio);
            parameters.Add("@iCveTecnico", idTecnico);
            parameters.Add("@iCveZona", idZona);
            // Solo con valor: el SP anterior al script 25 no tiene el parámetro.
            if (idRevisor.HasValue) parameters.Add("@iCveRevisor", idRevisor);
            parameters.Add("@cBusqueda", cBusqueda);
            parameters.Add("@iPagina", iPagina);
            parameters.Add("@iTamPagina", iTamPagina);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_PrimeraRevision_Lista", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_RevisionListaDTO();
            dto.Filas = (await multi.ReadAsync<REDABI_RevisionFilaDTO>()).AsList();
            dto.Pestanas = (await multi.ReadAsync<REDABI_RevisionPestanaDTO>()).AsList();
            // Sin el script 25 el SP no trae el tercer resultado.
            if (!multi.IsConsumed)
                dto.Revisores = (await multi.ReadAsync<REDABI_RevisionRevisorDTO>()).AsList();
            dto.iTotalFilas = dto.Filas.Count > 0 ? dto.Filas[0].iTotalFilas : 0;
            return dto;
        }

        public async Task<REDABI_RevisionDetalleDTO> ObtenerDetalle(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_PrimeraRevision_Detalle", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_RevisionDetalleDTO();
            dto.Encabezado = await multi.ReadFirstOrDefaultAsync<REDABI_RevisionEncabezadoDTO>();
            dto.Renglones = (await multi.ReadAsync<REDABI_RevisionRenglonDTO>()).AsList();
            dto.Observaciones = (await multi.ReadAsync<REDABI_RevisionObservacionDTO>()).AsList();
            dto.Aprobaciones = (await multi.ReadAsync<REDABI_RevisionAprobacionDTO>()).AsList();
            dto.Revisados = (await multi.ReadAsync<REDABI_RevisionRevisadoDTO>()).AsList();
            return dto;
        }

        public async Task<List<REDABI_RevisionEdicionDTO>> ObtenerEdicionPermitida(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);
            var result = await connection.QueryAsync<REDABI_RevisionEdicionDTO>(
                "dbo.REDABI_PrimeraRevision_EdicionComunidad", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<string?> MarcarRenglon(int idUsuario, REDABI_RevisionRenglonMarcarDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cObjeto", modelo.cObjeto);
            parameters.Add("@iCveObjeto", modelo.iCveObjeto);
            parameters.Add("@iCveTipoDocumento", modelo.iCveTipoDocumento);
            parameters.Add("@bSinObservacion", modelo.bSinObservacion);

            return await connection.QueryFirstOrDefaultAsync<string?>(
                "dbo.REDABI_PrimeraRevision_Renglon_Marcar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<object> CrearObservacion(int idUsuario, REDABI_RevisionCrearObservacionDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cObjeto", modelo.cObjeto);
            parameters.Add("@iCveObjeto", modelo.iCveObjeto);
            parameters.Add("@iCveTipoDocumento", modelo.iCveTipoDocumento);
            parameters.Add("@cObservacion", modelo.cObservacion);

            var result = await connection.QueryFirstAsync(
                "dbo.REDABI_PrimeraRevision_Observacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return new { iCveObservacion = (int)result.iCveObservacion, bObligatorio = (bool)result.bObligatorio };
        }

        public async Task<bool> RegistrarConsultaDocumento(int idUsuario, int? idRol, REDABI_RevisionConsultaDocumentoDTO modelo, string? cIP, string? cUserAgent)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveRol", idRol);
            parameters.Add("@cAccion", modelo.cAccion);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cObjeto", modelo.cObjeto);
            parameters.Add("@iCveObjeto", modelo.iCveObjeto);
            parameters.Add("@iCveTipoDocumento", modelo.iCveTipoDocumento);
            parameters.Add("@iCveDocumento", modelo.iCveDocumento);
            parameters.Add("@cGoogleDriveFileId", modelo.cGoogleDriveFileId);
            parameters.Add("@iSegundos", modelo.iSegundos);
            parameters.Add("@cIP", cIP);
            parameters.Add("@cUserAgent", cUserAgent);

            await connection.ExecuteAsync(
                "dbo.REDABI_Revision_ConsultaDocumento_Registrar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Dictaminar(int idUsuario, int idObservacion, REDABI_RevisionDictaminarDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveObservacion", idObservacion);
            parameters.Add("@bAtendida", modelo.bAtendida);
            parameters.Add("@cObservacion", modelo.cObservacion);

            return await connection.QueryFirstAsync<bool>(
                "dbo.REDABI_PrimeraRevision_Dictaminar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<string> Aprobar(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            return await connection.QueryFirstAsync<string>(
                "dbo.REDABI_PrimeraRevision_Aprobar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> MandarCorreccion(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            return await connection.QueryFirstAsync<int>(
                "dbo.REDABI_PrimeraRevision_MandarCorreccion", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<string?> QuitarObservacion(int idUsuario, int idObservacion)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveObservacion", idObservacion);

            return await connection.QueryFirstOrDefaultAsync<string?>(
                "dbo.REDABI_PrimeraRevision_Observacion_Quitar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> EnviarCorreccion(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            return await connection.QueryFirstAsync<int>(
                "dbo.REDABI_PrimeraRevision_EnviarCorreccion", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> Enviar(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            return await connection.QueryFirstAsync<int>(
                "dbo.REDABI_PrimeraRevision_Enviar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> Retirar(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            return await connection.QueryFirstAsync<bool>(
                "dbo.REDABI_PrimeraRevision_Retirar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_RevisionBandejaDTO> ObtenerBandeja(int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_PrimeraRevision_Bandeja", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_RevisionBandejaDTO();
            dto.Comunidades = (await multi.ReadAsync<REDABI_RevisionBandejaFilaDTO>()).AsList();
            dto.Revisores = (await multi.ReadAsync<REDABI_RevisionBandejaRevisorDTO>()).AsList();
            return dto;
        }

        public async Task<REDABI_RevisionAsignarResultadoDTO> AsignarLote(int idUsuario, int idUsuarioDestino, string cComunidades)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveUsuarioDestino", idUsuarioDestino);
            parameters.Add("@cComunidades", cComunidades);

            return await connection.QueryFirstAsync<REDABI_RevisionAsignarResultadoDTO>(
                "dbo.REDABI_PrimeraRevision_AsignarLote", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<List<REDABI_RevisionSeguimientoDTO>> ObtenerSeguimiento(int idUsuario, DateTime? dFecha)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@dFecha", dFecha?.Date, DbType.Date);

            var result = await connection.QueryAsync<REDABI_RevisionSeguimientoDTO>(
                "dbo.REDABI_PrimeraRevision_Seguimiento", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<REDABI_RevisionCorteDTO> ObtenerCorte(int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);

            return await connection.QueryFirstAsync<REDABI_RevisionCorteDTO>(
                "dbo.REDABI_Revision_Corte_Obtener", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_RevisionCorteDTO> GuardarCorte(int idUsuario, string? cHora)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@cHora", cHora, DbType.AnsiString, size: 5);

            return await connection.QueryFirstAsync<REDABI_RevisionCorteDTO>(
                "dbo.REDABI_Revision_Corte_Guardar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_RevisionAperturasDTO> ObtenerAperturas(int idUsuario, int idComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", idComunidad);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_Revision_Apertura_Listar", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_RevisionAperturasDTO();
            dto.Encabezado = await multi.ReadFirstOrDefaultAsync<REDABI_RevisionAperturaEncabezadoDTO>();
            dto.Bloques = (await multi.ReadAsync<REDABI_RevisionAperturaBloqueDTO>()).AsList();
            dto.Piezas = (await multi.ReadAsync<REDABI_RevisionAperturaPiezaDTO>()).AsList();
            dto.Historial = (await multi.ReadAsync<REDABI_RevisionAperturaHistorialDTO>()).AsList();
            dto.Renglones = (await multi.ReadAsync<REDABI_RevisionAperturaRenglonDTO>()).AsList();
            return dto;
        }

        public async Task<object> AbrirApertura(int idUsuario, REDABI_RevisionAperturaAbrirDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@cBloque", modelo.cBloque);
            parameters.Add("@iDias", modelo.iDias);
            parameters.Add("@cMotivo", modelo.cMotivo);

            var result = await connection.QueryFirstAsync(
                "dbo.REDABI_Revision_Apertura_Abrir", parameters, commandType: CommandType.StoredProcedure);
            return new { iCveApertura = (int)result.iCveApertura, dFechaVence = (DateTime)result.dFechaVence };
        }

        public async Task<bool> CerrarApertura(int idUsuario, int idApertura)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveApertura", idApertura);

            return await connection.QueryFirstAsync<bool>(
                "dbo.REDABI_Revision_Apertura_Cerrar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_RevisionReporteDTO> ObtenerReporte(int idUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_PrimeraRevision_Reporte", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);

            // Sin el script 08 el SP devuelve un solo resultado: las otras hojas quedan vacías.
            var dto = new REDABI_RevisionReporteDTO();
            dto.Seguimiento = (await multi.ReadAsync<dynamic>()).AsList();
            if (!multi.IsConsumed) { dto.Observaciones = (await multi.ReadAsync<dynamic>()).AsList(); }
            if (!multi.IsConsumed) { dto.Desempeno = (await multi.ReadAsync<dynamic>()).AsList(); }
            return dto;
        }

        public async Task<REDABI_AsignacionTecnicosDTO> ObtenerTecnicosCZ(int idEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveEntidadFederativa", idEntidad);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_UsuarioTecnico_Listar", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_AsignacionTecnicosDTO();
            dto.Coordinadores = (await multi.ReadAsync<REDABI_AsignacionCoordinadorDTO>()).AsList();
            dto.Tecnicos = (await multi.ReadAsync<REDABI_AsignacionTecnicoDTO>()).AsList();
            return dto;
        }

        public async Task<int> GuardarTecnicosCZ(int idUsuarioCZ, REDABI_AsignacionGuardarDTO modelo, int idUsuarioRegistro)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuarioCZ);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@cTecnicos", string.Join(",", modelo.tecnicos ?? new List<int>()));
            parameters.Add("@iCveUsuarioRegistro", idUsuarioRegistro);

            return await connection.QueryFirstAsync<int>(
                "dbo.REDABI_UsuarioTecnico_Guardar", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<REDABI_RevisionFiltrosDTO> ObtenerFiltros(int idUsuario, int idEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveEntidadFederativa", idEntidad);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_PrimeraRevision_Filtros", parameters, commandType: CommandType.StoredProcedure);

            var dto = new REDABI_RevisionFiltrosDTO();
            dto.Tecnicos = (await multi.ReadAsync<REDABI_RevisionTecnicoDTO>()).AsList();
            dto.Zonas = (await multi.ReadAsync<REDABI_RevisionZonaDTO>()).AsList();
            return dto;
        }

        public async Task<List<REDABI_NotificacionItemDTO>> ObtenerNotificaciones(int idUsuario, int idRol, int? idTecnico, int? idEntidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveRol", idRol);
            parameters.Add("@iCveTecnico", idTecnico);
            parameters.Add("@iCveEntidadFederativa", idEntidad);

            var result = await connection.QueryAsync<REDABI_NotificacionItemDTO>(
                "dbo.REDABI_Revision_Notificaciones_Obtener", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<object> GuardarPersonasProductoras(int idUsuario, REDABI_RevisionGuardarProductoresDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@iCveComunidad", modelo.iCveComunidad);
            parameters.Add("@iPersonasProductoras", modelo.iPersonasProductoras);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_Revision_ProductoresParticipantes_Guardar", parameters, commandType: CommandType.StoredProcedure)
                ?? new { iPersonasProductoras = modelo.iPersonasProductoras };
        }

        public async Task<List<REDABI_RevisionReporteAvanzaDiaFilaDTO>> ObtenerReporteAvanzaDia(int idUsuario, DateTime fecha, DateTime? fechaFin = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@dFecha", fecha.Date);
            // Solo con rango: un SP sin @dFechaFin (antes del script 37) sigue sirviendo el reporte de un día.
            if (fechaFin.HasValue && fechaFin.Value.Date != fecha.Date)
                parameters.Add("@dFechaFin", fechaFin.Value.Date);

            var result = await connection.QueryAsync<REDABI_RevisionReporteAvanzaDiaFilaDTO>(
                "dbo.REDABI_Revision_ReporteAvanzaDia", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<List<REDABI_RevisionReporteNoAvanzaDiaFilaDTO>> ObtenerReporteNoAvanzaDia(int idUsuario, DateTime fecha, DateTime? fechaFin = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", idUsuario);
            parameters.Add("@dFecha", fecha.Date);
            // Solo con rango: un SP sin @dFechaFin (antes del script 37) sigue sirviendo el reporte de un día.
            if (fechaFin.HasValue && fechaFin.Value.Date != fecha.Date)
                parameters.Add("@dFechaFin", fechaFin.Value.Date);

            var result = await connection.QueryAsync<REDABI_RevisionReporteNoAvanzaDiaFilaDTO>(
                "dbo.REDABI_Revision_ReporteNoAvanzaDia", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }
    }
}
