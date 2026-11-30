using Microsoft.AspNetCore.Http;
using REDABI.Model.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface ISeguimientoVegetativoService
    {
        Task<List<CatEtapaFenologicaDTO>> ListarEtapasFenologicas();
        Task<List<SeguimientoVegetativoDTO>> ListarPorComunidad(int iCveComunidad);
        Task<List<SeguimientoVegetativoDTO>> ListarPorProductor(int iCveProductor);
        Task<object> RegistrarAvance(InsertarSeguimientoVegetativoDTO dto, IFormFile? foto);
    }
}
