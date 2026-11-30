using REDABI.Model.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios
{
    public interface IBitacoraRepository
    {
        Task<List<BitacoraActividadDTO>> ListarBitacoras(int? iCveEntidadFederativa, int? iCveMunicipio, int? iCveTecnico, int? iCveComunidad, int? iCveTipoActividad, DateTime? fechaInicio, DateTime? fechaFin);
        Task<BitacoraActividadDTO?> ObtenerBitacoraPorId(int iCveBitacora);
        Task<int> InsertarBitacora(InsertarBitacoraDTO dto, string? fotoUrl, string? driveFileId);
        Task<List<CatTipoActividadBitacoraDTO>> ListarTiposActividad();
        Task<bool> ValidarBitacora(ValidarBitacoraDTO dto);
    }
}
