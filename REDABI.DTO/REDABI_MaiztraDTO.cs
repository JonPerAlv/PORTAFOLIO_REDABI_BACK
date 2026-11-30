using System.Collections.Generic;

namespace REDABI.DTO
{
    /// <summary>
    /// Ficha de gira de La Maíztra: comunidades milperas activas dentro de un radio alrededor
    /// de una localidad INEGI. Solo conteos; ningún campo identifica a un productor. El
    /// encabezado sale del primer result set de <c>dbo.REDABI_Maiztra_FichaGira</c> y las dos
    /// listas de los siguientes. Los porcentajes los calcula el front sobre
    /// <see cref="iProductores"/>, para no redondear dos veces.
    /// </summary>
    public class REDABI_MaiztraFichaGiraDTO
    {
        public string cLugar { get; set; } = "";
        public string cEstado { get; set; } = "";
        public int iRadioKm { get; set; }
        public int iComunidades { get; set; }
        public int iProductores { get; set; }
        public int iMujeres { get; set; }
        public int iHablantes { get; set; }
        public int iTecnicos { get; set; }

        /// <summary>Fecha del servidor al consultar, <c>yyyy-MM-dd</c>: las cifras son en vivo.</summary>
        public string cCorte { get; set; } = "";

        /// <summary>
        /// Centro del mapa: la localidad INEGI pedida. Nulo si el SP aplicado todavía es el de
        /// tres result sets; el front entonces no dibuja el mapa.
        /// </summary>
        public double? dLatitud { get; set; }
        public double? dLongitud { get; set; }

        public List<REDABI_MaiztraLenguaDTO> lenguas { get; set; } = new();
        public List<REDABI_MaiztraMunicipioDTO> municipios { get; set; } = new();

        /// <summary>
        /// Una entrada por comunidad activa del radio, con lo que muestra su popup en el mapa
        /// interactivo. No se le pasa al modelo: <c>ficha_gira</c> solo le manda cifras agregadas.
        /// </summary>
        public List<REDABI_MaiztraPuntoDTO> puntos { get; set; } = new();
    }

    /// <summary>
    /// Comunidad del mapa de la ficha. Todo salvo las coordenadas llega nulo o en 0 mientras el
    /// SP aplicado sea el del 2026-10-19, que solo devolvía coordenadas.
    /// </summary>
    public class REDABI_MaiztraPuntoDTO
    {
        public double dLatitud { get; set; }
        public double dLongitud { get; set; }
        public int iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cMunicipio { get; set; }
        public string? cLocalidad { get; set; }
        public int iProductores { get; set; }
        public int iMujeres { get; set; }
        public int iHablantes { get; set; }
        public double dDistanciaKm { get; set; }
        public string? cTecnico { get; set; }

        /// <summary>Del técnico asignado (<c>REDABI_Tecnico.cTelefono</c>); nulo si está vacío.</summary>
        public string? cTelefonoTecnico { get; set; }
    }

    /// <summary>
    /// Resumen territorial de La Maíztra: totales del territorio pedido y su desglose un
    /// nivel abajo. <see cref="cNivelDesglose"/> viaja como cadena a propósito
    /// ("Estado", "Municipio" o "Comunidad"): un enum saldría como número en el JSON.
    /// </summary>
    public class REDABI_MaiztraResumenDTO
    {
        public string cNivelDesglose { get; set; } = "";
        public int iProductores { get; set; }
        public int iMujeres { get; set; }
        public int iHombres { get; set; }
        public int iHablantes { get; set; }
        public int iComunidades { get; set; }
        public int iTecnicos { get; set; }

        /// <summary>Municipios con comunidades activas en el territorio pedido.</summary>
        public int iMunicipios { get; set; }
        public string cCorte { get; set; } = "";

        /// <summary>Años cumplidos, de la CURP; excluye edades &gt; 100. Nulo con el SP anterior.</summary>
        public decimal? dEdadPromedio { get; set; }

        /// <summary>Parcelas activas con superficie &gt; 0 de esos productores.</summary>
        public int iParcelas { get; set; }
        public decimal dSuperficieTotal { get; set; }

        /// <summary>Hectáreas por parcela, no por productor.</summary>
        public decimal? dSuperficiePromedio { get; set; }

        /// <summary>Ordenado por productores, de mayor a menor. Homónimos salen por separado.</summary>
        public List<REDABI_MaiztraDesgloseDTO> desglose { get; set; } = new();
        public List<REDABI_MaiztraLenguaDTO> lenguas { get; set; } = new();
    }

    public class REDABI_MaiztraDesgloseDTO
    {
        /// <summary>Clave del estado, municipio o comunidad, según <c>cNivelDesglose</c>.</summary>
        public int iClave { get; set; }
        public string cNombre { get; set; } = "";
        public int iProductores { get; set; }
        public int iMujeres { get; set; }
        public int iHombres { get; set; }
        public int iHablantes { get; set; }
        public int iComunidades { get; set; }
        public int iTecnicos { get; set; }

        /// <summary>Años cumplidos, de la CURP; excluye edades &gt; 100. Nulo con el SP anterior.</summary>
        public decimal? dEdadPromedio { get; set; }

        /// <summary>Parcelas activas con superficie &gt; 0 de esos productores.</summary>
        public int iParcelas { get; set; }
        public decimal dSuperficieTotal { get; set; }

        /// <summary>Hectáreas por parcela, no por productor.</summary>
        public decimal? dSuperficiePromedio { get; set; }
    }

    /// <summary>Lengua con 3 hablantes o más; debajo de eso el SP las omite.</summary>
    public class REDABI_MaiztraLenguaDTO
    {
        public string cLengua { get; set; } = "";
        public int iHablantes { get; set; }
    }

    public class REDABI_MaiztraMunicipioDTO
    {
        public string cMunicipio { get; set; } = "";
        public int iComunidades { get; set; }
    }

    /// <summary>
    /// Opción de los selectores del chat: un estado, municipio o localidad con productores.
    /// <see cref="cClave"/> es texto en los tres niveles porque la localidad (<c>CVE_LOC</c>)
    /// lleva ceros a la izquierda que un entero perdería.
    /// </summary>
    public class REDABI_MaiztraTerritorioDTO
    {
        public string cClave { get; set; } = "";
        public string cNombre { get; set; } = "";
        public int iProductores { get; set; }
    }
}
