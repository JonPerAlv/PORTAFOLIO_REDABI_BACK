using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace REDABI.DTO
{
    // ==================== OFICINAS CENTRALES ====================

    /// <summary>
    /// Grupo de avance del técnico. Los valores numéricos son los que devuelve el SP (0–3); en el JSON sale
    /// la cadena porque la API no registra <see cref="JsonStringEnumConverter"/> global y el front compara
    /// cadenas con ===.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum REDABI_OCGrupoAvance
    {
        SinListas = 0,
        MenosMitad = 1,
        MitadOMas = 2,
        Todas = 3
    }

    /// <summary>Semáforo de actividad del técnico; 1–3 como en el SP (umbrales ActividadVerde/Ambar).</summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum REDABI_OCNivelActividad
    {
        Verde = 1,
        Ambar = 2,
        Guinda = 3
    }

    /// <summary>
    /// Resultado de "Actualizar ahora". El SP solo da bEjecutado; Tope y EnCurso se distinguen porque el
    /// candado ocupado no trae dDisponible.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum REDABI_OCResultadoActualizar
    {
        Actualizado,
        Tope,
        EnCurso
    }

    public class REDABI_OCResumenDTO
    {
        public int iCveEntidadFederativa { get; set; }
        public string? cEstado { get; set; }
        public DateTime dCorte { get; set; }
        public DateTime dCalculo { get; set; }
        public int iMeta { get; set; }
        public int iComunidades { get; set; }
        public int iProductores { get; set; }
        public int iPadronSader { get; set; }
        public int iListas { get; set; }
        public int iProductoresEnListas { get; set; }
        public int iSoloFaltaAnexoVII { get; set; }
        public int iSinAnexoVII { get; set; }
        public int iTitularesNoListos { get; set; }
        public int iPadronBajoMeta { get; set; }
        public int iSinAnexoV { get; set; }
        public int iMenosDe10 { get; set; }
        public int iMunicipios { get; set; }
        public int iTecnicos { get; set; }
        public int iTecnicosSinListas { get; set; }
        public int iEnRevision { get; set; }
        public int? iRitmo7 { get; set; }
        public DateTime? dDiaAntes { get; set; }
        public int? iDiasParaTerminar { get; set; }
    }

    public class REDABI_OCTendenciaDTO
    {
        public DateTime dDia { get; set; }
        public int iComunidades { get; set; }
        public int iProductores { get; set; }
        public int iPadronSader { get; set; }
        public int iListas { get; set; }
        public bool bAproximado { get; set; }
    }

    public class REDABI_OCEmbudoDTO
    {
        public int iOrden { get; set; }
        public string? cClave { get; set; }
        public string? cNombre { get; set; }
        public int iComunidades { get; set; }
        public int iCumplenEste { get; set; }
        public int iSoloFaltaEste { get; set; }
        /// <summary>Acciones para completar las <see cref="iSoloFaltaEste"/>; 0 en los escalones que no son requisito.</summary>
        public int iAcciones { get; set; }
    }

    public class REDABI_OCTecnicosDTO
    {
        public int iTotal { get; set; }
        public List<REDABI_OCTecnicoDTO> Filas { get; set; } = new();
    }

    public class REDABI_OCTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        public string? cTecnico { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public string? cEstado { get; set; }
        public int iComunidades { get; set; }
        public int iProductores { get; set; }
        public int iPadronSader { get; set; }
        public int iListas { get; set; }
        public int iPctListas { get; set; }
        public int iSoloFaltaAnexoVII { get; set; }
        public int iTitularesNoListos { get; set; }
        public int iPadronBajoMeta { get; set; }
        public int iSinAnexoV { get; set; }
        public DateTime? dUltimaActividad { get; set; }
        public int? iDiasSinActividad { get; set; }
        // El SP los da como número con prefijo i; el JSON solo lleva la cadena.
        [JsonIgnore] public int iGrupoAvance { get; set; }
        [JsonIgnore] public int iNivelActividad { get; set; }
        [JsonIgnore] public int iTotal { get; set; }
        public REDABI_OCGrupoAvance cGrupoAvance => (REDABI_OCGrupoAvance)iGrupoAvance;
        public REDABI_OCNivelActividad cNivelActividad => (REDABI_OCNivelActividad)iNivelActividad;
    }

    public class REDABI_OCTecnicosDistribucionDTO
    {
        [JsonIgnore] public int iGrupoAvance { get; set; }
        [JsonIgnore] public int iNivelActividad { get; set; }
        public REDABI_OCGrupoAvance cGrupoAvance => (REDABI_OCGrupoAvance)iGrupoAvance;
        public REDABI_OCNivelActividad cNivelActividad => (REDABI_OCNivelActividad)iNivelActividad;
        public int iTecnicos { get; set; }
    }

    public class REDABI_OCRevisionEtapaDTO
    {
        public int iCveEntidadFederativa { get; set; }
        public string? cEtapa { get; set; }
        public int iExpedientes { get; set; }
        public decimal dDiasPromedio { get; set; }
        public int iDiasMax { get; set; }
        public int iEnRojo { get; set; }
        public DateTime dConsulta { get; set; }
    }

    public class REDABI_OCEnCorreccionDTO
    {
        public int iCveEntidadFederativa { get; set; }
        public int iExpedientes { get; set; }
        public int iObservaciones { get; set; }
        public int iTecnicos { get; set; }
        public int iEnVerde { get; set; }
        public int iEnAmbar { get; set; }
        public int iEnRojo { get; set; }
        public int? iDiasMax { get; set; }
        public int iCorregidas { get; set; }
        public decimal? dHorasPromCorreccion { get; set; }
        public DateTime dConsulta { get; set; }
    }

    public class REDABI_OCConfigDTO
    {
        public string? cClave { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public decimal dValor { get; set; }
        public string? cDescripcion { get; set; }
    }

    public class REDABI_OCActualizarDTO
    {
        [JsonIgnore] public bool bEjecutado { get; set; }
        public REDABI_OCResultadoActualizar cResultado =>
            bEjecutado ? REDABI_OCResultadoActualizar.Actualizado
            : dDisponible.HasValue ? REDABI_OCResultadoActualizar.Tope
            : REDABI_OCResultadoActualizar.EnCurso;
        public string? cMensaje { get; set; }
        public DateTime dCorte { get; set; }
        public DateTime? dCalculo { get; set; }
        public int? iComunidades { get; set; }
        public DateTime? dDisponible { get; set; }
    }
}
