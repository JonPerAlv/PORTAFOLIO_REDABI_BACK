using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IParcelasService
    {
        Task<List<REDABI_ParcelaDTO>> ListaPorProductor(int iCveProductor);
        Task<REDABI_ParcelaDTO?> ListaPorComunidad(int iCveComunidad);
        Task<string> ObtenerSiguienteClaveMAIC(int iCveComunidad, int iCveEntidadFederativa, int iCveMunicipio, string cLocalidad);
        Task<REDABI_ParcelaDTO?> Detalle(int id);
        Task<REDABI_ParcelaDTO> Crear(REDABI_ParcelaDTO modelo);
        Task<bool> Editar(REDABI_ParcelaDTO modelo);
        Task<bool> Eliminar(int id, int usuarioBaja);

        Task<List<REDABI_Parcelas_VariedadeDTO>> Variedades_Listar(int iCveParcela);
        Task<REDABI_Parcelas_VariedadeDTO> Variedades_Crear(REDABI_Parcelas_VariedadeDTO modelo);
        Task<bool> Variedades_Editar(REDABI_Parcelas_VariedadeDTO modelo);
        Task<bool> Variedades_Eliminar(int id);

        Task<List<REDABI_Parcelas_CultivosAsociadoDTO>> CultivosAsociados_Listar(int iCveParcela);
        Task<REDABI_Parcelas_CultivosAsociadoDTO> CultivosAsociados_Crear(REDABI_Parcelas_CultivosAsociadoDTO modelo);
        Task<bool> CultivosAsociados_Editar(REDABI_Parcelas_CultivosAsociadoDTO modelo);
        Task<bool> CultivosAsociados_Eliminar(int id);
    }
}
