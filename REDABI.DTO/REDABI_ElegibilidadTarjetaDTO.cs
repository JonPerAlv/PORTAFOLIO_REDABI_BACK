using System;
using System.Collections.Generic;

namespace REDABI.DTO
{
    public class REDABI_ElegibilidadTarjetaDTO
    {
        public bool bComunidadElegible { get; set; }
        public int iTotalProductoresParticipantes { get; set; }
        public int iProductoresSaderCumplen { get; set; }
        public int iTotalProductoresRegistrados { get; set; }
        public ElegibilidadComunidadDTO Comunidad { get; set; } = new ElegibilidadComunidadDTO();
        public ElegibilidadComiteTitularDTO Presidente { get; set; } = new ElegibilidadComiteTitularDTO();
        public ElegibilidadComiteTitularDTO Tesorero { get; set; } = new ElegibilidadComiteTitularDTO();
        public List<ElegibilidadProductorDetalleDTO> Productores { get; set; } = new List<ElegibilidadProductorDetalleDTO>();
    }

    public class ElegibilidadComunidadDTO
    {
        public int iCveComunidad { get; set; }
        public string cNombreComunidad { get; set; } = string.Empty;
        public string cClaveComunidad { get; set; } = string.Empty;
        public bool bActiva { get; set; }
        public bool bTieneAnexoV { get; set; }
        public bool bTieneAnexoVII { get; set; }
        public bool bCumple { get; set; }
        public List<string> Faltantes { get; set; } = new List<string>();
    }

    public class ElegibilidadComiteTitularDTO
    {
        public string cCargo { get; set; } = string.Empty; // "Presidente Propietario" | "Tesorero Propietario"
        public int? iCveProductor { get; set; }
        public string cNombreCompleto { get; set; } = string.Empty;
        public string cCURP { get; set; } = string.Empty;
        public string cTelefonoMovil { get; set; } = string.Empty;
        public string cEmail { get; set; } = string.Empty;
        public string cDomicilio { get; set; } = string.Empty;
        public string cNumero { get; set; } = string.Empty;
        public int? iCP { get; set; }
        public bool bAsignado { get; set; }
        public bool bTieneNombre { get; set; }
        public bool bTieneTelefono { get; set; }
        public bool bTieneEmail { get; set; }
        public bool bTieneDomicilio { get; set; }
        public bool bTieneNumero { get; set; }
        public bool bTieneCP { get; set; }
        public bool bTieneINE { get; set; }
        public bool bTieneCURPDoc { get; set; }
        public bool bTieneComprobanteDomicilio { get; set; }
        public bool bCumple { get; set; }
        public List<string> Faltantes { get; set; } = new List<string>();
    }

    public class ElegibilidadProductorDetalleDTO
    {
        public int iCveProductor { get; set; }
        public string cNombreCompleto { get; set; } = string.Empty;
        public string cCURP { get; set; } = string.Empty;
        public bool bActivo { get; set; }
        public bool bNombreValido { get; set; }
        public bool bCurpValida { get; set; }
        public bool bUbicacionCatalogo { get; set; }
        public bool bParcelaActiva { get; set; }
        public bool bSuperficieValida { get; set; }
        public decimal dSuperficieTotal { get; set; }
        public bool bCoordenadasEnMexico { get; set; }
        public bool bCoordenadaNoDefault { get; set; }
        public bool bTieneINE { get; set; }
        public bool bTieneCURPDoc { get; set; }
        public bool bCumpleSader { get; set; }
        public List<string> Faltantes { get; set; } = new List<string>();
    }

    public class REDABI_GuardarComiteTitularDTO
    {
        public int iCveComunidad { get; set; }
        public string cCargo { get; set; } = string.Empty; // "PRESIDENTE" | "TESORERO"
        public int iCveProductor { get; set; }
        public string? cNombre { get; set; }
        public string? cPrimerApellido { get; set; }
        public string? cSegundoApellido { get; set; }
        public string? cTelefonoMovil { get; set; }
        public string? cEmail { get; set; }
        public string? cDomicilio { get; set; }
        public string? cNumero { get; set; }
        public int? iCP { get; set; }
        public int iCveUsuarioModifico { get; set; }
    }
}
