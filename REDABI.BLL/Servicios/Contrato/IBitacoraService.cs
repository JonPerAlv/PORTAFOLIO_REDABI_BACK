using Microsoft.AspNetCore.Http;
using REDABI.Model.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IBitacoraService
    {
        Task<List<CatTipoActividadBitacoraDTO>> ListarTiposActividad();
        Task<List<BitacoraActividadDTO>> ListarBitacoras(int? iCveEntidadFederativa, int? iCveMunicipio, int? iCveTecnico, int? iCveComunidad, int? iCveTipoActividad, DateTime? fechaInicio, DateTime? fechaFin);
        Task<bool> ValidarBitacora(ValidarBitacoraDTO dto, int? iCveUsuarioActual);
        Task<byte[]> ExportarCsv(int? iCveEntidadFederativa, int? iCveMunicipio, int? iCveTecnico, int? iCveComunidad, int? iCveTipoActividad, DateTime? fechaInicio, DateTime? fechaFin);
        Task<object> RegistrarActividad(InsertarBitacoraDTO dto, IFormFile? foto, int iCveUsuarioRegistro);
        Task<byte[]> DescargarFichaPdf(int iCveBitacora, int? entidadFiltro, int? tecnicoFiltro, bool esNC);
    }
}
