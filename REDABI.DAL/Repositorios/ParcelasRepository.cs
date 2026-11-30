using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Linq;

namespace REDABI.DAL.Repositorios
{
    public class ParcelasRepository : IParcelasRepository
    {
        public async Task<List<REDABI_ParcelaDTO>> ListaPorProductor(int iCveProductor)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveProductor", iCveProductor);
            
            var result = await connection.QueryAsync<REDABI_ParcelaDTO>(
                "dbo.REDABI_Parcelas_ListaPorProductor", parameters, commandType: CommandType.StoredProcedure);
                
            var parcelasList = result.AsList();
            
            var resultRazas = await connection.QueryAsync<dynamic>(
                "dbo.REDABI_Parcelas_ListaRazasMaizPorProductor", 
                new { iCveProductor }, commandType: CommandType.StoredProcedure);
            var razasList = resultRazas.AsList();

            var razasLookup = razasList.ToLookup(x => (int)x.iCveParcela, x => (int)x.iCveRazaMaiz);

            foreach(var p in parcelasList) {
                p.listaComercializacion = new List<REDABI_Parcelas_ComercializacionDTO>();
                p.listaRazasMaiz = razasLookup[p.iCveParcela].ToList();
            }
            
            return parcelasList;
        }

        public async Task<string> ObtenerSiguienteClaveMAIC(int iCveComunidad, int iCveEntidadFederativa, int iCveMunicipio, string cLocalidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);
            parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", iCveMunicipio);

            var clave = await connection.QueryFirstOrDefaultAsync<string>(
                "dbo.SP_REDABI_Parcelas_GenerarSiguienteClaveMAIC",
                parameters,
                commandType: CommandType.StoredProcedure);

            return clave ?? string.Empty;
        }

        public async Task<REDABI_ParcelaDTO?> ListaPorComunidad(int iCveComunidad)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveComunidad", iCveComunidad);

            var result = await connection.QueryFirstOrDefaultAsync<REDABI_ParcelaDTO>(
                "dbo.SP_REDABI_Parcelas_ListaPorComunidad",
                parameters, 
                commandType: CommandType.StoredProcedure);

            if (result != null)
            {
                result.listaComercializacion = (await connection.QueryAsync<REDABI_Parcelas_ComercializacionDTO>(
                    "dbo.SP_REDABI_Parcelas_ListarComercializacion",
                    new { iCveParcela = result.iCveParcela },
                    commandType: CommandType.StoredProcedure)).AsList();

                result.listaRazasMaiz = (await connection.QueryAsync<int>(
                    "dbo.SP_REDABI_Parcelas_ListarRazasMaiz",
                    new { iCveParcela = result.iCveParcela },
                    commandType: CommandType.StoredProcedure)).AsList();
            }
            return result;
        }

        public async Task<REDABI_ParcelaDTO?> Detalle(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", id);
            
            using var multi = await connection.QueryMultipleAsync("dbo.REDABI_Parcelas_Detalle", parameters, commandType: CommandType.StoredProcedure);
            var parcela = await multi.ReadFirstOrDefaultAsync<REDABI_ParcelaDTO>();
            if (parcela != null) {
                parcela.listaComercializacion = (await multi.ReadAsync<REDABI_Parcelas_ComercializacionDTO>()).AsList();
                var razas = await connection.QueryAsync<int>(
                    "dbo.SP_REDABI_Parcelas_ListarRazasMaiz",
                    new { iCveParcela = id },
                    commandType: CommandType.StoredProcedure);
                parcela.listaRazasMaiz = razas.AsList();
            }
            return parcela;
        }

        public async Task<REDABI_ParcelaDTO> Crear(REDABI_ParcelaDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            int? idProductor = modelo.iCveProductor > 0 ? modelo.iCveProductor : null;
            int? idComunidad = modelo.iCveComunidad > 0 ? modelo.iCveComunidad : null;

            parameters.Add("@iCveProductor", idProductor);
            parameters.Add("@iCveComunidad", idComunidad);
            parameters.Add("@cNombrePredio", modelo.cNombrePredio);
            parameters.Add("@dSuperficie", modelo.dSuperficie);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@cClaveGeo", modelo.cClaveGeo);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@dAltitud", modelo.dAltitud);
            parameters.Add("@iCvePosesion", modelo.iCvePosesion);
            parameters.Add("@iCveTopoforma", modelo.iCveTopoforma);
            parameters.Add("@iCveTipoSuelo", modelo.iCveTipoSuelo);
            parameters.Add("@iCveRegimenHidrico", modelo.iCveRegimenHidrico);
            parameters.Add("@iCveCicloAgricola", modelo.iCveCicloAgricola);
            parameters.Add("@iCveSistemaCultivo", modelo.iCveSistemaCultivo);
            parameters.Add("@iPorcentajeMaizNativo", modelo.iPorcentajeMaizNativo);
            parameters.Add("@iPorcentajeMaizHibrido", modelo.iPorcentajeMaizHibrido);
            parameters.Add("@iCveUsuarioRegistro", modelo.iCveUsuarioRegistro);
            parameters.Add("@cClaveMAIC", modelo.cClaveMAIC);

            parameters.Add("@bPredioVegetacionNatural", modelo.bPredioVegetacionNatural);
            parameters.Add("@iCveInstrumentoAcreditaPosesion", modelo.iCveInstrumentoAcreditaPosesion);
            parameters.Add("@iCveEstadoTerreno", modelo.iCveEstadoTerreno);
            parameters.Add("@bParcelaDentroCobertura", modelo.bParcelaDentroCobertura);
            parameters.Add("@bParcelaExiste", modelo.bParcelaExiste);
            parameters.Add("@bSuperficieCorresponde", modelo.bSuperficieCorresponde);
            parameters.Add("@bParcelaDestinaMaiz", modelo.bParcelaDestinaMaiz);
            parameters.Add("@bPersonaDesarrollaActividades", modelo.bPersonaDesarrollaActividades);
            parameters.Add("@bFotografias", modelo.bFotografias);
            parameters.Add("@bCroquis", modelo.bCroquis);
            parameters.Add("@bPoligono", modelo.bPoligono);
            parameters.Add("@iNumeroEvidencias", modelo.iNumeroEvidencias);
            parameters.Add("@cObservaciones", modelo.cObservaciones);
            parameters.Add("@bInformacionVerificada", modelo.bInformacionVerificada);
            parameters.Add("@bInconsistencias", modelo.bInconsistencias);
            parameters.Add("@bRequiereInformacion", modelo.bRequiereInformacion);
            parameters.Add("@cOtroRegimenPosesion", modelo.cOtroRegimenPosesion);
            parameters.Add("@cOtroTipoContrato", modelo.cOtroTipoContrato);
            parameters.Add("@dFechaVisita", modelo.dFechaVisita);
            parameters.Add("@dFechaPresencia", modelo.dFechaPresencia);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.REDABI_Parcelas_Crear", parameters, commandType: CommandType.StoredProcedure);
            modelo.iCveParcela = result != null ? Convert.ToInt32(result.iCveParcela) : 0;
            
            if (modelo.iCveParcela > 0 && modelo.listaComercializacion != null) {
                foreach(var com in modelo.listaComercializacion) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_Comercializacion_Guardar", new { iCveParcela = modelo.iCveParcela, cCanalVenta = com.cCanalVenta, cDestino = com.cDestino }, commandType: CommandType.StoredProcedure);
                }
            }
            
            if (modelo.iCveParcela > 0 && modelo.listaRazasMaiz != null) {
                foreach(var raza in modelo.listaRazasMaiz) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_RazasMaiz_Guardar", new { iCveParcela = modelo.iCveParcela, iCveRazaMaiz = raza }, commandType: CommandType.StoredProcedure);
                }
            }
            
            return modelo;
        }

        public async Task<bool> Editar(REDABI_ParcelaDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            int? idProductor = modelo.iCveProductor > 0 ? modelo.iCveProductor : null;
            int? idComunidad = modelo.iCveComunidad > 0 ? modelo.iCveComunidad : null;

            parameters.Add("@iCveParcela", modelo.iCveParcela);
            parameters.Add("@iCveProductor", idProductor);
            parameters.Add("@iCveComunidad", idComunidad);
            parameters.Add("@cNombrePredio", modelo.cNombrePredio);
            parameters.Add("@dSuperficie", modelo.dSuperficie);
            parameters.Add("@iCveEntidadFederativa", modelo.iCveEntidadFederativa);
            parameters.Add("@iCveMunicipio", modelo.iCveMunicipio);
            parameters.Add("@cLocalidad", modelo.cLocalidad);
            parameters.Add("@cClaveGeo", modelo.cClaveGeo);
            parameters.Add("@dLatitud", modelo.dLatitud);
            parameters.Add("@dLongitud", modelo.dLongitud);
            parameters.Add("@dAltitud", modelo.dAltitud);
            parameters.Add("@iCvePosesion", modelo.iCvePosesion);
            parameters.Add("@iCveTopoforma", modelo.iCveTopoforma);
            parameters.Add("@iCveTipoSuelo", modelo.iCveTipoSuelo);
            parameters.Add("@iCveRegimenHidrico", modelo.iCveRegimenHidrico);
            parameters.Add("@iCveCicloAgricola", modelo.iCveCicloAgricola);
            parameters.Add("@iCveSistemaCultivo", modelo.iCveSistemaCultivo);
            parameters.Add("@iPorcentajeMaizNativo", modelo.iPorcentajeMaizNativo);
            parameters.Add("@iPorcentajeMaizHibrido", modelo.iPorcentajeMaizHibrido);
            parameters.Add("@cClaveMAIC", modelo.cClaveMAIC);

            parameters.Add("@bPredioVegetacionNatural", modelo.bPredioVegetacionNatural);
            parameters.Add("@iCveInstrumentoAcreditaPosesion", modelo.iCveInstrumentoAcreditaPosesion);
            parameters.Add("@iCveEstadoTerreno", modelo.iCveEstadoTerreno);
            parameters.Add("@bParcelaDentroCobertura", modelo.bParcelaDentroCobertura);
            parameters.Add("@bParcelaExiste", modelo.bParcelaExiste);
            parameters.Add("@bSuperficieCorresponde", modelo.bSuperficieCorresponde);
            parameters.Add("@bParcelaDestinaMaiz", modelo.bParcelaDestinaMaiz);
            parameters.Add("@bPersonaDesarrollaActividades", modelo.bPersonaDesarrollaActividades);
            parameters.Add("@bFotografias", modelo.bFotografias);
            parameters.Add("@bCroquis", modelo.bCroquis);
            parameters.Add("@bPoligono", modelo.bPoligono);
            parameters.Add("@iNumeroEvidencias", modelo.iNumeroEvidencias);
            parameters.Add("@cObservaciones", modelo.cObservaciones);
            parameters.Add("@bInformacionVerificada", modelo.bInformacionVerificada);
            parameters.Add("@bInconsistencias", modelo.bInconsistencias);
            parameters.Add("@bRequiereInformacion", modelo.bRequiereInformacion);
            parameters.Add("@cOtroRegimenPosesion", modelo.cOtroRegimenPosesion);
            parameters.Add("@cOtroTipoContrato", modelo.cOtroTipoContrato);
            parameters.Add("@dFechaVisita", modelo.dFechaVisita);
            parameters.Add("@dFechaPresencia", modelo.dFechaPresencia);
            parameters.Add("@iCveUsuario", modelo.iCveUsuarioRegistro);

            await connection.ExecuteAsync(
                "dbo.REDABI_Parcelas_Editar", parameters, commandType: CommandType.StoredProcedure);
                
            await connection.ExecuteAsync("dbo.sp_Parcelas_Comercializacion_Limpiar", new { iCveParcela = modelo.iCveParcela }, commandType: CommandType.StoredProcedure);
            if (modelo.listaComercializacion != null) {
                foreach(var com in modelo.listaComercializacion) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_Comercializacion_Guardar", new { iCveParcela = modelo.iCveParcela, cCanalVenta = com.cCanalVenta, cDestino = com.cDestino }, commandType: CommandType.StoredProcedure);
                }
            }
            
            await connection.ExecuteAsync("dbo.sp_Parcelas_RazasMaiz_Limpiar", new { iCveParcela = modelo.iCveParcela }, commandType: CommandType.StoredProcedure);
            if (modelo.listaRazasMaiz != null) {
                foreach(var raza in modelo.listaRazasMaiz) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_RazasMaiz_Guardar", new { iCveParcela = modelo.iCveParcela, iCveRazaMaiz = raza }, commandType: CommandType.StoredProcedure);
                }
            }
            
            return true;
        }

        public async Task<bool> Eliminar(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", id);
            await connection.ExecuteAsync(
                "dbo.REDABI_Parcelas_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<REDABI_Parcelas_VariedadeDTO>> Variedades_Listar(int iCveParcela)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", iCveParcela);
            var result = await connection.QueryAsync<REDABI_Parcelas_VariedadeDTO>(
                "dbo.sp_Parcelas_Variedades_Listar", parameters, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }

        public async Task<REDABI_Parcelas_VariedadeDTO> Variedades_Crear(REDABI_Parcelas_VariedadeDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", modelo.iCveParcela);
            parameters.Add("@bEsHibrido", modelo.bEsHibrido);
            parameters.Add("@cNombreLocal", modelo.cNombreLocal);
            parameters.Add("@cColorGrano", modelo.cColorGrano);
            parameters.Add("@dKgSiembra", modelo.dKgSiembra);
            parameters.Add("@iPorcentajeAutoconsumo", modelo.iPorcentajeAutoconsumo);
            parameters.Add("@iPorcentajeVenta", modelo.iPorcentajeVenta);
            parameters.Add("@bActivo", modelo.bActivo);
            parameters.Add("@iCveTipoCultivo", modelo.iCveTipoCultivo > 0 ? modelo.iCveTipoCultivo : (int?)null);
            parameters.Add("@cOtroCultivo", modelo.cOtroCultivo);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.sp_Parcelas_Variedades_Crear", parameters, commandType: CommandType.StoredProcedure);
            modelo.iCveParcelaVariedad = result != null ? Convert.ToInt32(result.iCveParcelaVariedad) : 0;
            return modelo;
        }

        public async Task<bool> Variedades_Editar(REDABI_Parcelas_VariedadeDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcelaVariedad", modelo.iCveParcelaVariedad);
            parameters.Add("@bEsHibrido", modelo.bEsHibrido);
            parameters.Add("@cNombreLocal", modelo.cNombreLocal);
            parameters.Add("@cColorGrano", modelo.cColorGrano);
            parameters.Add("@dKgSiembra", modelo.dKgSiembra);
            parameters.Add("@iPorcentajeAutoconsumo", modelo.iPorcentajeAutoconsumo);
            parameters.Add("@iPorcentajeVenta", modelo.iPorcentajeVenta);
            parameters.Add("@bActivo", modelo.bActivo);
            parameters.Add("@iCveTipoCultivo", modelo.iCveTipoCultivo > 0 ? modelo.iCveTipoCultivo : (int?)null);
            parameters.Add("@cOtroCultivo", modelo.cOtroCultivo);
            await connection.ExecuteAsync(
                "dbo.sp_Parcelas_Variedades_Editar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Variedades_Eliminar(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcelaVariedad", id);
            await connection.ExecuteAsync(
                "dbo.sp_Parcelas_Variedades_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<REDABI_Parcelas_CultivosAsociadoDTO>> CultivosAsociados_Listar(int iCveParcela)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", iCveParcela);
            
            using var multi = await connection.QueryMultipleAsync("dbo.sp_Parcelas_CultivosAsociados_Listar", parameters, commandType: CommandType.StoredProcedure);
            var list = (await multi.ReadAsync<REDABI_Parcelas_CultivosAsociadoDTO>()).AsList();
            var otrosCultivos = (await multi.ReadAsync<dynamic>()).AsList();
            var otrosCultivosLookup = otrosCultivos.ToLookup(x => (int)x.iCveParcelaCultivoAsociado, x => (int)x.iCveCultivo);
            foreach(var item in list) {
                item.listaOtrosCultivos = otrosCultivosLookup[item.iCveParcelaCultivoAsociado].ToList();
            }
            return list;
        }

        public async Task<REDABI_Parcelas_CultivosAsociadoDTO> CultivosAsociados_Crear(REDABI_Parcelas_CultivosAsociadoDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", modelo.iCveParcela);
            parameters.Add("@bFrijol", modelo.bFrijol);
            parameters.Add("@cNombreLocalFrijol", modelo.cNombreLocalFrijol);
            parameters.Add("@cColorGranoFrijol", modelo.cColorGranoFrijol);
            parameters.Add("@iCveHabitoCrecimientoFrijol", modelo.iCveHabitoCrecimientoFrijol);
            parameters.Add("@bCalabaza", modelo.bCalabaza);
            parameters.Add("@cNombreLocalCalabaza", modelo.cNombreLocalCalabaza);
            parameters.Add("@iCveColorCalabaza", modelo.iCveColorCalabaza);
            parameters.Add("@iCveRazaCalabaza", modelo.iCveRazaCalabaza);
            parameters.Add("@bQuelites", modelo.bQuelites);
            parameters.Add("@cNombreComunQuelite", modelo.cNombreComunQuelite);
            parameters.Add("@bChile", modelo.bChile);
            parameters.Add("@cNombreLocalChile", modelo.cNombreLocalChile);
            parameters.Add("@bOtros", modelo.bOtros);
            parameters.Add("@bActivo", modelo.bActivo);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "dbo.sp_Parcelas_CultivosAsociados_Crear", parameters, commandType: CommandType.StoredProcedure);
            modelo.iCveParcelaCultivoAsociado = result != null ? Convert.ToInt32(result.iCveParcelaCultivoAsociado) : 0;
            
            if (modelo.iCveParcelaCultivoAsociado > 0 && modelo.listaOtrosCultivos != null) {
                foreach(var cult in modelo.listaOtrosCultivos) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_OtrosCultivos_Guardar", new { iCveParcelaCultivoAsociado = modelo.iCveParcelaCultivoAsociado, iCveCultivo = cult }, commandType: CommandType.StoredProcedure);
                }
            }
            
            return modelo;
        }

        public async Task<bool> CultivosAsociados_Editar(REDABI_Parcelas_CultivosAsociadoDTO modelo)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcelaCultivoAsociado", modelo.iCveParcelaCultivoAsociado);
            parameters.Add("@bFrijol", modelo.bFrijol);
            parameters.Add("@cNombreLocalFrijol", modelo.cNombreLocalFrijol);
            parameters.Add("@cColorGranoFrijol", modelo.cColorGranoFrijol);
            parameters.Add("@iCveHabitoCrecimientoFrijol", modelo.iCveHabitoCrecimientoFrijol);
            parameters.Add("@bCalabaza", modelo.bCalabaza);
            parameters.Add("@cNombreLocalCalabaza", modelo.cNombreLocalCalabaza);
            parameters.Add("@iCveColorCalabaza", modelo.iCveColorCalabaza);
            parameters.Add("@iCveRazaCalabaza", modelo.iCveRazaCalabaza);
            parameters.Add("@bQuelites", modelo.bQuelites);
            parameters.Add("@cNombreComunQuelite", modelo.cNombreComunQuelite);
            parameters.Add("@bChile", modelo.bChile);
            parameters.Add("@cNombreLocalChile", modelo.cNombreLocalChile);
            parameters.Add("@bOtros", modelo.bOtros);
            parameters.Add("@bActivo", modelo.bActivo);
            await connection.ExecuteAsync(
                "dbo.sp_Parcelas_CultivosAsociados_Editar", parameters, commandType: CommandType.StoredProcedure);
                
            await connection.ExecuteAsync("dbo.sp_Parcelas_OtrosCultivos_Limpiar", new { iCveParcelaCultivoAsociado = modelo.iCveParcelaCultivoAsociado }, commandType: CommandType.StoredProcedure);
            if (modelo.listaOtrosCultivos != null) {
                foreach(var cult in modelo.listaOtrosCultivos) {
                    await connection.ExecuteAsync("dbo.sp_Parcelas_OtrosCultivos_Guardar", new { iCveParcelaCultivoAsociado = modelo.iCveParcelaCultivoAsociado, iCveCultivo = cult }, commandType: CommandType.StoredProcedure);
                }
            }
                
            return true;
        }

        public async Task<bool> CultivosAsociados_Eliminar(int id)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcelaCultivoAsociado", id);
            await connection.ExecuteAsync(
                "dbo.sp_Parcelas_CultivosAsociados_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }
    }
}
