using System;

namespace REDABI.DTO
{
    public partial class REDABI_ParcelaDTO
    {
        public int iCveParcela { get; set; }
        public int? iCveProductor { get; set; }
        public int? iCveComunidad { get; set; }
        public string? cNombrePredio { get; set; }
        public decimal dSuperficie { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        public string cLocalidad { get; set; } = null!;
        public string? cClaveGeo { get; set; }
        public decimal dLatitud { get; set; }
        public decimal dLongitud { get; set; }
        public decimal? dAltitud { get; set; }
        public int? iCvePosesion { get; set; }
        public int? iCveTopoforma { get; set; }
        public int? iCveTipoSuelo { get; set; }
        public int? iCveRegimenHidrico { get; set; }
        public int? iCveCicloAgricola { get; set; }
        public int? iCveSistemaCultivo { get; set; }
        public int? iPorcentajeMaizNativo { get; set; }
        public int? iPorcentajeMaizHibrido { get; set; }
        public bool? bActivo { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public int iCveUsuarioRegistro { get; set; }
        
        public int? iCvePersonasDependen { get; set; }
        public int? iCveMesesProduccion { get; set; }
        public bool? bVendeProduccion { get; set; }
        public string? cClaveMAIC { get; set; }
        public bool? bPredioVegetacionNatural { get; set; }

        public int? iCveInstrumentoAcreditaPosesion { get; set; }

        public int? iCveEstadoTerreno { get; set; }

        public bool? bParcelaDentroCobertura { get; set; }

        public bool? bParcelaExiste { get; set; }

        public bool? bSuperficieCorresponde { get; set; }

        public bool? bParcelaDestinaMaiz { get; set; }

        public bool? bPersonaDesarrollaActividades { get; set; }

        public bool? bFotografias { get; set; }

        public bool? bCroquis { get; set; }

        public bool? bPoligono { get; set; }

        public int? iNumeroEvidencias { get; set; }

        public string? cObservaciones { get; set; }

        public bool? bInformacionVerificada { get; set; }

        public bool? bInconsistencias { get; set; }

        public bool? bRequiereInformacion { get; set; }
        public string? cOtroTipoContrato { get; set; }
        public string? cOtroRegimenPosesion { get; set; }
        public DateTime? dFechaVisita { get; set; }
        public DateTime? dFechaPresencia { get; set; }

        public System.Collections.Generic.List<REDABI_Parcelas_ComercializacionDTO> listaComercializacion { get; set; } = new System.Collections.Generic.List<REDABI_Parcelas_ComercializacionDTO>();
        
        public System.Collections.Generic.List<int> listaRazasMaiz { get; set; } = new System.Collections.Generic.List<int>();
    }
}
