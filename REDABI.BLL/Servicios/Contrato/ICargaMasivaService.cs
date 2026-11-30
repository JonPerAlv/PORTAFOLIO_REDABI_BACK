using REDABI.DTO;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface ICargaMasivaService
    {
        Task<ResultadoValidacionCargaMasivaDTO> ValidarCargaMasiva(List<TecnicoCargaMasivaDTO> registros);
        Task<ResultadoCargaMasivaDTO> ProcesarCargaMasiva(CargaMasivaRequestDTO request);
    }
}
