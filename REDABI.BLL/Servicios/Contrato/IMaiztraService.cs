using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IMaiztraService
    {
        Task<REDABI_MaiztraFichaGiraDTO> FichaGira(int iCveEntidadFederativa, int iCveMunicipio, string? cCveLocalidad, int iRadioKm);
        Task<REDABI_MaiztraResumenDTO> Resumen(int? iCveEntidadFederativa, int? iCveMunicipio);
        Task<List<REDABI_MaiztraTerritorioDTO>> Territorios(int? iCveEntidadFederativa, int? iCveMunicipio);
        Task<REDABI_MaiztraRespuestaDTO> Conversar(int iCveUsuario, REDABI_MaiztraConversarDTO pregunta);
    }
}
