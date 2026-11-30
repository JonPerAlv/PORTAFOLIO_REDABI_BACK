using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;

namespace REDABI.DTO
{
    // ==================== PRIMERA REVISIÓN ====================

    public class REDABI_RevisionListaDTO
    {
        [JsonPropertyName("filas")]
        public List<REDABI_RevisionFilaDTO> Filas { get; set; } = new();
        [JsonIgnore]
        public List<REDABI_RevisionFilaDTO> lstFilas { get => Filas; set => Filas = value; }
        [JsonPropertyName("pestanas")]
        public List<REDABI_RevisionPestanaDTO> Pestanas { get; set; } = new();
        [JsonIgnore]
        public List<REDABI_RevisionPestanaDTO> lstPestanas { get => Pestanas; set => Pestanas = value; }
        /// <summary>Opciones del filtro de revisor; vacío si la etapa del usuario no asigna comunidades.</summary>
        [JsonPropertyName("revisores")]
        public List<REDABI_RevisionRevisorDTO> Revisores { get; set; } = new();
        [JsonIgnore]
        public List<REDABI_RevisionRevisorDTO> lstRevisores { get => Revisores; set => Revisores = value; }
        public int iTotalFilas { get; set; }
    }

    /// <summary>iCveUsuario 0 es "Sin asignar".</summary>
    public class REDABI_RevisionRevisorDTO
    {
        public int iCveUsuario { get; set; }
        public string? cNombre { get; set; }
        public int iTotal { get; set; }
    }

    public class REDABI_RevisionFilaDTO
    {
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cLocalidad { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cMunicipio { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public int? iCveExpedienteRevision { get; set; }
        public string? cEtapa { get; set; }
        public string? cSituacion { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaEtapa { get; set; }
        public DateTime? dFechaValidado { get; set; }
        public int iObservacionesAbiertas { get; set; }
        public DateTime? dFechaUltimaObservacion { get; set; }
        public int iObservacionesTotal { get; set; }
        public int iAperturasTotal { get; set; }
        public int iAperturasVigentes { get; set; }
        public bool? bCumpleRequisitos { get; set; }
        public string? cFaltantes { get; set; }
        public int? iPadron { get; set; }
        public int? iMeta { get; set; }
        public int? iCveRevisorAsignado { get; set; }
        public string? cRevisorAsignado { get; set; }
        public int iTotalFilas { get; set; }
    }

    public class REDABI_RevisionPestanaDTO
    {
        public string cPestana { get; set; } = string.Empty;
        public int iTotal { get; set; }
    }

    /// <summary>
    /// Un renglón que la cadena bloquea mientras la comunidad está en revisión y si el usuario puede
    /// editarlo (lo observado se abre). Sin revisión activa todo llega permitido y cEtapa nula.
    /// </summary>
    public class REDABI_RevisionEdicionDTO
    {
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public bool bPermitido { get; set; }
        public string? cEtapa { get; set; }
    }

    public class REDABI_RevisionDetalleDTO
    {
        public REDABI_RevisionEncabezadoDTO? Encabezado { get; set; }
        public List<REDABI_RevisionRenglonDTO> Renglones { get; set; } = new();
        public List<REDABI_RevisionObservacionDTO> Observaciones { get; set; } = new();
        public List<REDABI_RevisionAprobacionDTO> Aprobaciones { get; set; } = new();
        public List<REDABI_RevisionRevisadoDTO> Revisados { get; set; } = new();
    }

    public class REDABI_RevisionEncabezadoDTO
    {
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cLocalidad { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cMunicipio { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        /// <summary>Productores activos de la comunidad. Sustituye a la meta de la sección 1, que ya no cuenta en la revisión.</summary>
        public int? iRegistrados { get; set; }
        public int? iCveExpedienteRevision { get; set; }
        public string? cEtapa { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaEtapa { get; set; }
        public DateTime? dFechaValidado { get; set; }
        public string? cTipoPerfil { get; set; }
        public string? cEtapaUsuario { get; set; }
        public string? cEtapaVista { get; set; }
        public bool bPuedeRevisar { get; set; }
        public bool bPuedeAprobar { get; set; }
        public bool bPuedeMandar { get; set; }
        public string? cFaltaParaAprobar { get; set; }
        public bool bPuedeRetirar { get; set; }
        public int iCorregidasSinEnviar { get; set; }
        public int iObligatoriasSinCorregir { get; set; }
        public bool? bCumpleRequisitos { get; set; }
        public string? cFaltantes { get; set; }
        public int? iPadron { get; set; }
        public int? iCveRevisorAsignado { get; set; }
        public string? cRevisorAsignado { get; set; }
        public bool bPuedeLiberar { get; set; }
        public int? iPersonasProductoras { get; set; }
        public decimal? mMontoCalculado { get; set; }
        public bool bPuedeEditarPersonas { get; set; }
        public bool bTieneCapturaPropia { get; set; }
    }

    public class REDABI_RevisionGuardarProductoresDTO
    {
        public int iCveComunidad { get; set; }
        public int iPersonasProductoras { get; set; }
    }

    public class REDABI_RevisionReporteAvanzaDiaFilaDTO
    {
        public long No { get; set; }
        public string? IDComunidadMilpera { get; set; }
        public string? NombreComunidadMilpera { get; set; }
        public string? CVE_ENT { get; set; }
        public string? Estado { get; set; }
        public string? CVE_MUN { get; set; }
        public string? Municipio { get; set; }
        public string? CVE_LOC { get; set; }
        public string? Localidad { get; set; }
        public int NoPersonasProductoras { get; set; }
        public decimal? MontoAutorizado { get; set; }
        public string? NombrePresidencia { get; set; }
        public string? CurpPresidencia { get; set; }
        public string? NombreTesoreria { get; set; }
        public string? CurpTesoreria { get; set; }
        public string? TecnicoResponsable { get; set; }
        public string? Reviso { get; set; }
        public DateTime? dFechaRevision { get; set; }
        public DateTime? dDiaCorte { get; set; }
    }

    public class REDABI_RevisionReporteNoAvanzaDiaFilaDTO
    {
        public long No { get; set; }
        public string? IDComunidadMilpera { get; set; }
        public string? IDRedmaiz { get; set; }
        public string? NombreComunidadMilpera { get; set; }
        public string? CVE_ENT { get; set; }
        public string? Estado { get; set; }
        public string? CVE_MUN { get; set; }
        public string? Municipio { get; set; }
        public string? CVE_LOC { get; set; }
        public string? Localidad { get; set; }
        public int? ProductoresRegistrados { get; set; }
        public int? ProductoresActa { get; set; }
        public int? Diferencia { get; set; }
        public decimal? MontoAutorizado { get; set; }
        public string? NombrePresidencia { get; set; }
        public string? CurpPresidencia { get; set; }
        public string? NombreTesoreria { get; set; }
        public string? CurpTesoreria { get; set; }
        public string? TecnicoResponsable { get; set; }
        public string? ID_REMESA { get; set; }
        public string? Oficio { get; set; }
        public string? AnexoV { get; set; }
        public string? AnexoVII { get; set; }
        public string? ExpedienteProductores { get; set; }
        public string? Reviso { get; set; }
        public DateTime? dFechaRevision { get; set; }
        public DateTime? dDiaCorte { get; set; }
        public int? NumIntegrantesBaja { get; set; }
        public decimal? ModificacionMontoApoyo { get; set; }
        public string? Observaciones { get; set; }
    }

    public class REDABI_RevisionRenglonDTO
    {
        public string? cGrupo { get; set; }
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public int? iCveDocumento { get; set; }
        public string? cGoogleDriveFileId { get; set; }
        public string? cNombreArchivo { get; set; }
        public DateTime? dFechaDocumento { get; set; }
        public string? cValor { get; set; }
        public bool bObligatorio { get; set; }
        public string? cRenglon { get; set; }
        public string? cProductor { get; set; }
        public string? cCURP { get; set; }
        public int? iCveObservacion { get; set; }
        public string? cEstatusObservacion { get; set; }
        public string? cObservacionAbierta { get; set; }
        public string? cEstado { get; set; }
    }

    public class REDABI_RevisionObservacionDTO
    {
        public int iCveObservacion { get; set; }
        public int? iCveObservacionOrigen { get; set; }
        public string? cEtapa { get; set; }
        public int iCveRol { get; set; }
        public string? cDescRol { get; set; }
        public int iCveUsuarioObserva { get; set; }
        public string? cNombreObserva { get; set; }
        public DateTime dFechaObservacion { get; set; }
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public bool bObligatorio { get; set; }
        public string cObservacion { get; set; } = string.Empty;
        public string cEstatus { get; set; } = string.Empty;
        public string? cValorObservado { get; set; }
        public int? iCveDocumentoObservado { get; set; }
        public int? iCveDocumentoCorreccion { get; set; }
        public DateTime? dFechaCorreccion { get; set; }
        public int? iCveUsuarioDictamen { get; set; }
        public string? cNombreDictamen { get; set; }
        public DateTime? dFechaDictamen { get; set; }
        public string? cRenglon { get; set; }
        public string? cProductor { get; set; }
        public bool bCorregido { get; set; }
    }

    public class REDABI_RevisionAprobacionDTO
    {
        public string? cEtapa { get; set; }
        public int iCveRol { get; set; }
        public int iCveUsuario { get; set; }
        public string? cNombreUsuario { get; set; }
        public DateTime dFecha { get; set; }
    }

    public class REDABI_RevisionRevisadoDTO
    {
        public string? cEtapa { get; set; }
        public int iCveUsuario { get; set; }
        public string? cNombreUsuario { get; set; }
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public int? iCveDocumento { get; set; }
        public DateTime dFecha { get; set; }
    }

    // ==================== APERTURAS ====================

    /// <summary>
    /// Aperturas por bloque de una comunidad (REDABI_Revision_Apertura_Listar): qué puede hacer el usuario,
    /// los dos bloques (COMUNIDAD y TITULARES), las piezas de hoy de cada uno, el historial y sus renglones.
    /// Una apertura deja al técnico editar un bloque que la revisión bloquea, con motivo y vencimiento; el
    /// registro es por renglón y por puesto. En VALIDADO y PAGADA solo queda el registro.
    /// </summary>
    public class REDABI_RevisionAperturasDTO
    {
        public REDABI_RevisionAperturaEncabezadoDTO? Encabezado { get; set; }
        public List<REDABI_RevisionAperturaBloqueDTO> Bloques { get; set; } = new();
        public List<REDABI_RevisionAperturaPiezaDTO> Piezas { get; set; } = new();
        public List<REDABI_RevisionAperturaHistorialDTO> Historial { get; set; } = new();
        public List<REDABI_RevisionAperturaRenglonDTO> Renglones { get; set; } = new();
    }

    public class REDABI_RevisionAperturaEncabezadoDTO
    {
        public string? cEtapa { get; set; }
        public bool bPuedeAbrir { get; set; }
        public bool bPuedeTerminar { get; set; }
        public bool bSoloMarca { get; set; }
    }

    public class REDABI_RevisionAperturaBloqueDTO
    {
        public string cBloque { get; set; } = string.Empty;
        public string? cTitulo { get; set; }
        public string? cDescripcion { get; set; }
        /// <summary>Alguna pieza bloqueada por la revisión sin contar la apertura vigente.</summary>
        public bool bBloqueado { get; set; }
        public int? iCveAperturaVigente { get; set; }
        public DateTime? dFechaVence { get; set; }
    }

    public class REDABI_RevisionAperturaPiezaDTO
    {
        public string cBloque { get; set; } = string.Empty;
        public string cPuesto { get; set; } = string.Empty;
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public string? cPieza { get; set; }
        public string? cProductor { get; set; }
        public string? cCURP { get; set; }
    }

    public class REDABI_RevisionAperturaHistorialDTO
    {
        public int iCveApertura { get; set; }
        public string cBloque { get; set; } = string.Empty;
        public string? cEtapa { get; set; }
        public string cMotivo { get; set; } = string.Empty;
        public string? cNombreAbre { get; set; }
        public string? cRolAbre { get; set; }
        public DateTime dFechaApertura { get; set; }
        public DateTime dFechaVence { get; set; }
        public bool bVigente { get; set; }
        public DateTime? dFechaCierre { get; set; }
        public string? cMotivoCierre { get; set; }
        public string? cNombreCierra { get; set; }
        public bool? bCambio { get; set; }
    }

    public class REDABI_RevisionAperturaRenglonDTO
    {
        public int iCveApertura { get; set; }
        public string cPuesto { get; set; } = string.Empty;
        public int iOrden { get; set; }
        public string? cPieza { get; set; }
        public string? cValorAlAbrir { get; set; }
        public string? cValorAlCerrar { get; set; }
        public bool? bCambio { get; set; }
    }

    public class REDABI_RevisionAperturaAbrirDTO
    {
        public int iCveComunidad { get; set; }
        public string cBloque { get; set; } = string.Empty;
        public int iDias { get; set; }
        public string cMotivo { get; set; } = string.Empty;
    }

    public class REDABI_RevisionRenglonMarcarDTO
    {
        public int iCveComunidad { get; set; }
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public bool bSinObservacion { get; set; }
    }

    public class REDABI_RevisionCrearObservacionDTO
    {
        public int iCveComunidad { get; set; }
        public string cObjeto { get; set; } = string.Empty;
        public int iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public string cObservacion { get; set; } = string.Empty;
    }

    public class REDABI_RevisionDictaminarDTO
    {
        public bool bAtendida { get; set; }
        public string? cObservacion { get; set; }
    }

    /// <summary>
    /// Lo que el usuario hizo con un PDF (abrirlo en el visor, en otra pestaña, bajarlo o bajar el ZIP).
    /// Usuario, rol, IP y navegador no viajan aquí: salen del token y del request.
    /// </summary>
    public class REDABI_RevisionConsultaDocumentoDTO
    {
        public string cAccion { get; set; } = string.Empty;
        public int? iCveComunidad { get; set; }
        public string? cObjeto { get; set; }
        public int? iCveObjeto { get; set; }
        public int? iCveTipoDocumento { get; set; }
        public int? iCveDocumento { get; set; }
        public string? cGoogleDriveFileId { get; set; }
        public int? iSegundos { get; set; }
    }

    // ==================== ASIGNACIÓN DE TÉCNICOS AL CZ ====================

    public class REDABI_AsignacionTecnicosDTO
    {
        public List<REDABI_AsignacionCoordinadorDTO> Coordinadores { get; set; } = new();
        public List<REDABI_AsignacionTecnicoDTO> Tecnicos { get; set; } = new();
    }

    public class REDABI_AsignacionCoordinadorDTO
    {
        public int iCveUsuario { get; set; }
        public string? cNombre { get; set; }
        public string? cUsuario { get; set; }
        public int iTecnicos { get; set; }
    }

    public class REDABI_AsignacionTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cMunicipio { get; set; }
        public int? iCveUsuario { get; set; }
        public string? cNombreCZ { get; set; }
        public int iComunidadesEnRevision { get; set; }
    }

    public class REDABI_AsignacionGuardarDTO
    {
        public int iCveEntidadFederativa { get; set; }
        public List<int> tecnicos { get; set; } = new();
    }

    /// <summary>
    /// Opciones de los filtros por técnico y por zona de Revisiones, para un estado. "Sin zona"
    /// no viene aquí: la pantalla la agrega y viaja en Lista como iCveZona = 0.
    /// </summary>
    public class REDABI_RevisionFiltrosDTO
    {
        public List<REDABI_RevisionTecnicoDTO> Tecnicos { get; set; } = new();
        public List<REDABI_RevisionZonaDTO> Zonas { get; set; } = new();
    }

    public class REDABI_RevisionTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
    }

    public class REDABI_RevisionZonaDTO
    {
        public int iCveZona { get; set; }
        public string? cZona { get; set; }
    }

    // ==================== ASIGNACIÓN DEL JEFE ====================

    /// <summary>
    /// Bandeja del jefe de Subgerencia o N23 Nacional: todo lo que está hoy en su etapa, primero lo
    /// que no tiene revisor. Revisores = a quién puede asignar (activos de su rol, él incluido).
    /// </summary>
    public class REDABI_RevisionBandejaDTO
    {
        public List<REDABI_RevisionBandejaFilaDTO> Comunidades { get; set; } = new();
        public List<REDABI_RevisionBandejaRevisorDTO> Revisores { get; set; } = new();
    }

    public class REDABI_RevisionBandejaFilaDTO
    {
        public int iCveComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cEntidadFederativa { get; set; }
        public string? cMunicipio { get; set; }
        public string? cNombreTecnico { get; set; }
        public int iCveExpedienteRevision { get; set; }
        public string? cEstatus { get; set; }
        public DateTime? dFechaLlegada { get; set; }
        public bool bLlegoHoy { get; set; }
        public int? iCveRevisorAsignado { get; set; }
        public string? cRevisorAsignado { get; set; }
        public DateTime? dFechaAsignacion { get; set; }
        /// <summary>El asignado ya no está activo en el rol: la comunidad se queda a su nombre hasta que el jefe la reasigne.</summary>
        public bool bRevisorInactivo { get; set; }
    }

    public class REDABI_RevisionBandejaRevisorDTO
    {
        public int iCveUsuario { get; set; }
        public string? cNombre { get; set; }
        public int iPendientes { get; set; }
    }

    public class REDABI_RevisionAsignarLoteDTO
    {
        public int iCveUsuarioDestino { get; set; }
        public List<int> comunidades { get; set; } = new();
    }

    public class REDABI_RevisionAsignarResultadoDTO
    {
        public int iAsignadas { get; set; }
        public int iReasignadas { get; set; }
        public int iSinCambio { get; set; }
    }

    /// <summary>Un revisor en el seguimiento diario del jefe (día de 0:00 a 23:59).</summary>
    public class REDABI_RevisionSeguimientoDTO
    {
        public int iCveUsuario { get; set; }
        public string? cRevisor { get; set; }
        public bool bActivo { get; set; }
        public int iPendientes { get; set; }
        public int iAvanzaron { get; set; }
        public int iObservadas { get; set; }
    }

    /// <summary>
    /// Corte de hoy de la etapa del jefe (GET/PUT Revision/Corte). Lo aprobado u observado desde
    /// cHora cuenta para el día siguiente en Seguimiento y en los Excel Avanza / No avanza.
    /// </summary>
    public class REDABI_RevisionCorteDTO
    {
        public DateTime dDia { get; set; }
        public string cHora { get; set; } = "18:00";
        public bool bPersonalizado { get; set; }
        public bool bCerrado { get; set; }
        public string? cModifico { get; set; }
        public DateTime? dFechaModificacion { get; set; }
    }

    /// <summary>cHora "HH:mm"; null = cerrar el corte ahora.</summary>
    public class REDABI_RevisionCorteGuardarDTO
    {
        public string? cHora { get; set; }
    }

    // ==================== REPORTE ====================

    /// <summary>
    /// Una hoja del Excel por lista. Las filas son DapperRow: sus llaves ya son los encabezados
    /// en español y no pasan por camelCase (STJ no aplica la política a llaves de diccionario).
    /// </summary>
    public class REDABI_RevisionReporteDTO
    {
        public List<dynamic> Seguimiento { get; set; } = new();
        public List<dynamic> Observaciones { get; set; } = new();
        public List<dynamic> Desempeno { get; set; } = new();
    }

    // ==================== CAMPANA ====================

    public class REDABI_NotificacionItemDTO
    {
        public string cCategoria { get; set; } = string.Empty; // PARA_CORREGIR, TE_REGRESARON
        public int iCveComunidad { get; set; }
        public string cNombreComunidad { get; set; } = string.Empty;
        public int iTotalObservaciones { get; set; }
        public DateTime? dFechaReciente { get; set; }
        public string? cRolEmisor { get; set; }
        public string? cResumenObservacion { get; set; }
    }

    public class REDABI_NotificacionesCampanaDTO
    {
        public int Total { get; set; }
        public List<REDABI_NotificacionItemDTO> ParaCorregir { get; set; } = new();
        public List<REDABI_NotificacionItemDTO> TeRegresaron { get; set; } = new();
        public int ExpedientesEnBandeja { get; set; }
    }
}
