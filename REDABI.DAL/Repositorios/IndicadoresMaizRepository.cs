﻿using Dapper;
using Microsoft.Data.SqlClient;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using REDABI.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public class IndicadoresMaizRepository : IIndicadoresMaizRepository
    {
        public async Task<IMCatalogosDTO> ObtenerCatalogos(bool bSoloActivos = true)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@bSoloActivos", bSoloActivos);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_IM_Catalogos_Lista",
                parameters,
                commandType: CommandType.StoredProcedure);

            var dto = new IMCatalogosDTO
            {
                Ciclos = (await multi.ReadAsync<IMCicloDTO>()).AsList(),
                Catalogos = (await multi.ReadAsync<IMCatalogoItemDTO>()).AsList(),
                Etapas = (await multi.ReadAsync<IMEtapaCatalogoDTO>()).AsList(),
                Actividades = (await multi.ReadAsync<IMActividadCatalogoDTO>()).AsList()
            };

            return dto;
        }

        public async Task<List<IMModuloDTO>> ListarModulos(int iCveUsuario, int? iCveCiclo = null)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@iCveCiclo", iCveCiclo);

            var rows = await connection.QueryAsync<IMModuloDTO>(
                "dbo.REDABI_IM_Modulos_Lista",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rows.AsList();
        }

        // Alcance en REDABI_IM_Parcela_PuedeConsultar (misma regla que REDABI_IM_Modulos_Lista).
        public async Task<bool> PuedeConsultarParcela(int iCveUsuario, int iCveParcela)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_IM_Parcela_PuedeConsultar",
                new { iCveUsuario, iCveParcela },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EsTecnicoDueno(int iCveUsuario, int iCveTecnico)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<bool>(
                "dbo.REDABI_IM_Usuario_EsTecnico",
                new { iCveUsuario, iCveTecnico },
                commandType: CommandType.StoredProcedure);
        }
        public async Task<IMInstrumentoDTO> ObtenerInstrumento(int iCveParcela, int? iCveCiclo, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveParcela", iCveParcela);
            parameters.Add("@iCveCiclo", iCveCiclo);
            parameters.Add("@iCveUsuario", iCveUsuario);

            using var multi = await connection.QueryMultipleAsync(
                "dbo.REDABI_IM_Instrumento_Obtener",
                parameters,
                commandType: CommandType.StoredProcedure);

            var instrumento = await multi.ReadFirstOrDefaultAsync<IMInstrumentoDTO>();
            if (instrumento == null)
                throw new Exception("Módulo de innovación no encontrado.");

            instrumento.Etapas = (await multi.ReadAsync<IMInstrumentoEtapaDTO>()).AsList();
            instrumento.Actividades = (await multi.ReadAsync<int>()).AsList();
            instrumento.Fuerzas = (await multi.ReadAsync<IMInstrumentoFuerzaDTO>()).AsList();
            instrumento.Siniestros = (await multi.ReadAsync<int>()).AsList();

            return instrumento;
        }

        public async Task<bool> GuardarInstrumento(int iCveInstrumento, int iCveUsuario, IMInstrumentoDTO dto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveInstrumento", iCveInstrumento);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@dAltitud", dto.dAltitud);
            parameters.Add("@iCveTextura", dto.iCveTextura);
            parameters.Add("@iCvePendiente", dto.iCvePendiente);
            parameters.Add("@dFechaSiembra", dto.dFechaSiembra);
            parameters.Add("@dFechaCosecha", dto.dFechaCosecha);
            parameters.Add("@iCveSemilla", dto.iCveSemilla);
            parameters.Add("@iCveColor", dto.iCveColor);
            parameters.Add("@cColorOtro", dto.cColorOtro);
            parameters.Add("@cVariedad", dto.cVariedad);
            parameters.Add("@iCveRegimenHidrico", dto.iCveRegimenHidrico);
            parameters.Add("@iCveSupSiniestrada", dto.iCveSupSiniestrada);
            parameters.Add("@cSiniestroOtro", dto.cSiniestroOtro);
            parameters.Add("@iCveMetodoRiego", dto.iCveMetodoRiego);
            parameters.Add("@iCveFuenteAgua", dto.iCveFuenteAgua);
            parameters.Add("@cFuenteOtra", dto.cFuenteOtra);
            parameters.Add("@dSuperficieCosechada", dto.dSuperficieCosechada);
            parameters.Add("@dRendimientoKgHa", dto.dRendimientoKgHa);
            parameters.Add("@iPctAutoconsumo", dto.iPctAutoconsumo);
            parameters.Add("@iPctIntercambio", dto.iPctIntercambio);
            parameters.Add("@iPctVenta", dto.iPctVenta);
            parameters.Add("@dPrecioVentaKg", dto.dPrecioVentaKg);
            parameters.Add("@dOtrosIngresos", dto.dOtrosIngresos);
            parameters.Add("@cEtapasJson", JsonSerializer.Serialize(dto.Etapas ?? new List<IMInstrumentoEtapaDTO>()));
            parameters.Add("@cActividadesJson", JsonSerializer.Serialize(dto.Actividades ?? new List<int>()));
            parameters.Add("@cFuerzasJson", JsonSerializer.Serialize(dto.Fuerzas ?? new List<IMInstrumentoFuerzaDTO>()));
            parameters.Add("@cSiniestrosJson", JsonSerializer.Serialize(dto.Siniestros ?? new List<int>()));

            var ok = await connection.QueryFirstOrDefaultAsync<bool>(
                "dbo.REDABI_IM_Instrumento_Guardar",
                parameters,
                commandType: CommandType.StoredProcedure);

            return ok;
        }

        public async Task<bool> FinalizarInstrumento(int iCveInstrumento, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveInstrumento", iCveInstrumento);
            parameters.Add("@iCveUsuario", iCveUsuario);

            var ok = await connection.QueryFirstOrDefaultAsync<bool>(
                "dbo.REDABI_IM_Instrumento_Finalizar",
                parameters,
                commandType: CommandType.StoredProcedure);

            return ok;
        }

        public async Task<bool> ReabrirInstrumento(int iCveInstrumento, int iCveUsuario)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveInstrumento", iCveInstrumento);
            parameters.Add("@iCveUsuario", iCveUsuario);

            var ok = await connection.QueryFirstOrDefaultAsync<bool>(
                "dbo.REDABI_IM_Instrumento_Reabrir",
                parameters,
                commandType: CommandType.StoredProcedure);

            return ok;
        }

        public async Task<IMInstrumentoFotoContextoDTO?> ObtenerContextoFoto(int iCveInstrumento)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<IMInstrumentoFotoContextoDTO>(
                "dbo.REDABI_IM_Instrumento_ContextoFoto",
                new { iCveInstrumento },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IMFotoDTO> GuardarFoto(int iCveInstrumento, int iCveUsuario, string cFileIdFoto, string cNombreArchivoFoto)
        {
            using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@iCveInstrumento", iCveInstrumento);
            parameters.Add("@iCveUsuario", iCveUsuario);
            parameters.Add("@cFileIdFoto", cFileIdFoto);
            parameters.Add("@cNombreArchivoFoto", cNombreArchivoFoto);

            var foto = await connection.QueryFirstOrDefaultAsync<IMFotoDTO>(
                "dbo.REDABI_IM_Instrumento_Foto_Guardar",
                parameters,
                commandType: CommandType.StoredProcedure);

            return foto ?? new IMFotoDTO
            {
                cFileIdFoto = cFileIdFoto,
                cNombreArchivoFoto = cNombreArchivoFoto,
                dFechaFoto = DateTime.Now
            };
        }
    }
}
