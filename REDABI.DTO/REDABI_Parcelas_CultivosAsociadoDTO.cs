using REDABI.Model;
namespace REDABI.DTO 
{ 
    public class REDABI_Parcelas_CultivosAsociadoDTO : REDABI_Parcelas_CultivosAsociado 
    { 
        public System.Collections.Generic.List<int> listaOtrosCultivos { get; set; } = new System.Collections.Generic.List<int>();
    } 
}
