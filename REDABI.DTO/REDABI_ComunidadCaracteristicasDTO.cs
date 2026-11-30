using System.Collections.Generic;

namespace REDABI.DTO
{
    public class REDABI_ComunidadCaracteristicasDTO
    {
        public decimal dSuperficieTotal { get; set; }
        public int iNumeroClasesLocales { get; set; }
        public List<string> NombresLocales { get; set; } = new List<string>();
        public List<SistemaCultivoDistribucionDTO> SistemasCultivo { get; set; } = new List<SistemaCultivoDistribucionDTO>();
    }

    public class SistemaCultivoDistribucionDTO
    {
        public string cSistemaCultivo { get; set; } = null!;
        public int iProductores { get; set; }
    }
}
