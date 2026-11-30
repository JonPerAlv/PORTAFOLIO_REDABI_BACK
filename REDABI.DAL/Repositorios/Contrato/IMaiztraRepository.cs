using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.DAL.Repositorios.Contrato
{
    public interface IMaiztraRepository
    {
        Task<REDABI_MaiztraFichaGiraDTO> FichaGira(int iCveEntidadFederativa, int iCveMunicipio, string? cCveLocalidad, int iRadioKm);
        Task<REDABI_MaiztraResumenDTO> Resumen(int? iCveEntidadFederativa, int? iCveMunicipio);
        Task<List<REDABI_MaiztraTerritorioDTO>> Territorios(int? iCveEntidadFederativa, int? iCveMunicipio);
        Task<string?> ConfiguracionSecreta(string cClave);
        Task RegistrarBitacora(REDABI_MaiztraBitacoraDTO bitacora);
    }
}
