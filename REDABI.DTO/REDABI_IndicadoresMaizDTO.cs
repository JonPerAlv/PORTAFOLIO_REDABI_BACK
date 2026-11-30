using System;
using System.Collections.Generic;

namespace REDABI.DTO
{
    public class IMCicloDTO
    {
        public int iCveCiclo { get; set; }
        public string cNombre { get; set; } = string.Empty;
        public string cTemporada { get; set; } = string.Empty;
        public int iAnio { get; set; }
        public bool bVigente { get; set; }
        public bool bActivo { get; set; }
    }

    public class IMCatalogoItemDTO
    {
        public int iCveCatalogo { get; set; }
        public string cTipo { get; set; } = string.Empty;
        public string cDescripcion { get; set; } = string.Empty;
        public int iOrden { get; set; }
        public bool bPideCual { get; set; }
        public bool bActivo { get; set; }
    }

    public class IMEtapaCatalogoDTO
    {
        public int iCveEtapa { get; set; }
        public string cClave { get; set; } = string.Empty;
        public string cNombre { get; set; } = string.Empty;
        public string cColorFondo { get; set; } = string.Empty;
        public string cColorTexto { get; set; } = string.Empty;
        public bool bPideFuerza { get; set; }
        public string cEtiquetaActividades { get; set; } = string.Empty;
        public int iOrden { get; set; }
        public bool bActivo { get; set; }
    }

    public class IMActividadCatalogoDTO
    {
        public int iCveActividad { get; set; }
        public int iCveEtapa { get; set; }
        public string cDescripcion { get; set; } = string.Empty;
        public int iOrden { get; set; }
        public bool bPideCual { get; set; }
        public bool bActivo { get; set; }
    }

    public class IMCatalogosDTO
    {
        public List<IMCicloDTO> Ciclos { get; set; } = new();
        public List<IMCatalogoItemDTO> Catalogos { get; set; } = new();
        public List<IMEtapaCatalogoDTO> Etapas { get; set; } = new();
        public List<IMActividadCatalogoDTO> Actividades { get; set; } = new();
    }

    public class IMModuloDTO
    {
        public int iCveParcela { get; set; }
        public string cNombrePredio { get; set; } = string.Empty;
        public string cClaveMAIC { get; set; } = string.Empty;
        public int iCveComunidad { get; set; }
        public string cNombreComunidad { get; set; } = string.Empty;
        public int iCveEntidadFederativa { get; set; }
        public string cEntidad { get; set; } = string.Empty;
        public int iCveMunicipio { get; set; }
        public string cMunicipio { get; set; } = string.Empty;
        public decimal dSuperficie { get; set; }
        public int iCveTecnico { get; set; }
        public string cTecnico { get; set; } = string.Empty;
        public int iCveCiclo { get; set; }
        public string cCiclo { get; set; } = string.Empty;
        public bool bCicloVigente { get; set; }
        public int? iCveInstrumento { get; set; }
        public bool bIniciado { get; set; }
        public bool bFinalizado { get; set; }
        public bool bPuedeCapturar { get; set; }
        public int iSeccionesCompletas { get; set; }
    }

    public class IMInstrumentoEtapaDTO
    {
        public int iCveEtapa { get; set; }
        public decimal? dGastoHa { get; set; }
        public string? cOtraActividad { get; set; }
    }

    public class IMInstrumentoFuerzaDTO
    {
        public int iCveEtapa { get; set; }
        public int iCveFuerza { get; set; }
    }

    public class IMInstrumentoDTO
    {
        public int iCveInstrumento { get; set; }
        public int iCveParcela { get; set; }
        public int iCveCiclo { get; set; }
        public string cCiclo { get; set; } = string.Empty;
        public bool bCicloVigente { get; set; }
        public int iCveTecnico { get; set; }
        public bool bFinalizado { get; set; }
        public DateTime? dFechaFinalizado { get; set; }
        public bool bPuedeEditar { get; set; }

        // Ficha I (solo lectura desde el módulo)
        public string cNombrePredio { get; set; } = string.Empty;
        public string cClaveMAIC { get; set; } = string.Empty;
        public string cNombreComunidad { get; set; } = string.Empty;
        public string cTecnico { get; set; } = string.Empty;
        public string cCurpTecnico { get; set; } = string.Empty;
        public string cEntidad { get; set; } = string.Empty;
        public string cMunicipio { get; set; } = string.Empty;
        public string cLocalidad { get; set; } = string.Empty;
        public decimal? dLatitud { get; set; }
        public decimal? dLongitud { get; set; }
        public string cRegimenPropiedad { get; set; } = string.Empty;
        public decimal dSuperficie { get; set; }

        // Sección II
        public decimal? dAltitud { get; set; }
        public int? iCveTextura { get; set; }
        public int? iCvePendiente { get; set; }

        // Sección III
        public DateTime? dFechaSiembra { get; set; }
        public DateTime? dFechaCosecha { get; set; }
        public int? iCveSemilla { get; set; }
        public int? iCveColor { get; set; }
        public string? cColorOtro { get; set; }
        public string? cVariedad { get; set; }
        public int? iCveRegimenHidrico { get; set; }
        public int? iCveSupSiniestrada { get; set; }
        public string? cSiniestroOtro { get; set; }

        // Sección IV (riego condicional)
        public int? iCveMetodoRiego { get; set; }
        public int? iCveFuenteAgua { get; set; }
        public string? cFuenteOtra { get; set; }

        // Sección V
        public decimal? dSuperficieCosechada { get; set; }
        public decimal? dRendimientoKgHa { get; set; }

        // Sección VI
        public int? iPctAutoconsumo { get; set; }
        public int? iPctIntercambio { get; set; }
        public int? iPctVenta { get; set; }
        public decimal? dPrecioVentaKg { get; set; }
        public decimal? dOtrosIngresos { get; set; }

        // Sección VII
        public string? cFileIdFoto { get; set; }
        public string? cNombreArchivoFoto { get; set; }
        public DateTime? dFechaFoto { get; set; }
        public DateTime? dFechaModificacion { get; set; }

        // Hijos
        public List<IMInstrumentoEtapaDTO> Etapas { get; set; } = new();
        public List<int> Actividades { get; set; } = new();
        public List<IMInstrumentoFuerzaDTO> Fuerzas { get; set; } = new();
        public List<int> Siniestros { get; set; } = new();
    }

    public class IMFotoDTO
    {
        public string cFileIdFoto { get; set; } = string.Empty;
        public string cNombreArchivoFoto { get; set; } = string.Empty;
        public DateTime dFechaFoto { get; set; }
    }

    public class IMInstrumentoFotoContextoDTO
    {
        public int iCveInstrumento { get; set; }
        public int iCveParcela { get; set; }
        public int iCveTecnico { get; set; }
        public bool bFinalizado { get; set; }
        public bool bCicloVigente { get; set; }
        public string cClaveMAIC { get; set; } = string.Empty;
        public string cCiclo { get; set; } = string.Empty;
        public string cEntidad { get; set; } = string.Empty;
        public string? cFileIdFoto { get; set; }
        public string? cNombreArchivoFoto { get; set; }
    }
}
