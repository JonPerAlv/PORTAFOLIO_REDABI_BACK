using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;

namespace REDABI.DTO
{
    public class JcfCargaDTO
    {
        public int iCveSnapshot { get; set; }
        public string cNombreArchivo { get; set; }
        public string cTipoArchivo { get; set; }
        public string cHash { get; set; }
        public int iTotalFilas { get; set; }
        public string dFechaCorte { get; set; }
        public string cEstatus { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public bool bEsOficialVigente { get; set; }
        public int iTotalAprendicesSnapshot { get; set; }
        public int iTotalTutoresSnapshot { get; set; }
        public int iTotalPlanesSnapshot { get; set; }
    }

    public class JcfResultadoCargaDTO
    {
        public int iNuevasVinculaciones { get; set; }
        public int iExcepcionesDetectadas { get; set; }
        public int iBajasReconciliadas { get; set; }
        public string cMensaje { get; set; }
    }

    public class JcfExcepcionDTO
    {
        public int iCveExcepcion { get; set; }
        public string cNombreAprendiz { get; set; }
        public string cCurpAprendiz { get; set; }
        public string cNombreTutor { get; set; }
        public decimal dScoreSimilitud { get; set; }
        public string cTipoExcepcion { get; set; }
        public string cMotivoRechazo { get; set; }
        public bool bBloqueaPublicacion { get; set; }
        public string cSucursal { get; set; }
        public string cEstatus { get; set; }
        public DateTime dFechaRegistro { get; set; }
    }

    public class JcfTutorDTO
    {
        public int iCveTutor { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? cFolioSTPS { get; set; }
        public string? cEntidad { get; set; }
        public string? cMunicipio { get; set; }
        public int iAprendicesActuales { get; set; }
        public int iCapacidadMaxima { get; set; }
        public int iGuardianesValidados { get; set; }
        public decimal dPerfilPct { get; set; }
        public int iBajasEnCurso { get; set; }
        /// <summary>Jóvenes del tutor que ya causaron baja (TRAMITADA o CONFIRMADA), sin filtro de fecha.</summary>
        public int iBajasHistoricas { get; set; }
        /// <summary>Comunidades milperas activas del técnico de REDMAIZ ligado al tutor; 0 sin técnico.</summary>
        public int iComunidadesRedmaiz { get; set; }
        /// <summary>Jóvenes que ocupan plaza con el Perfil del Joven al 100%; 0 sin el script del 2026-11-04.</summary>
        public int iPerfilesCompletos { get; set; }
        /// <summary>De esas comunidades milperas, cuántas tienen 0 productores activos; 0 sin el script del 2026-11-14.</summary>
        public int iComunidades0Productores { get; set; }
        /// <summary>De esas comunidades milperas, cuántas tienen de 1 a 9 productores activos; 0 sin el script del 2026-11-14.</summary>
        public int iComunidades1a9Productores { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cEstatus { get; set; }

        // Nuevos campos del contrato (Sección 3)
        public string? cSedeLaboral { get; set; }
        public string? cPrimerApellido { get; set; }
        public string? cSegundoApellido { get; set; }
        public string? cNombre { get; set; }
        public string? cEstatusJCF { get; set; }
        public string? cFolioPlan { get; set; }
        public string? cObservaciones { get; set; }
    }

    public class JcfAprendizDTO
    {
        public int iCveAprendiz { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? cFolio { get; set; }
        public string? cEntidad { get; set; }
        public string? cEstatusVinculacion { get; set; }
        public decimal dPorcentajeAnexoB { get; set; }
        public int? iCveTutor { get; set; }
        public string? cNombreTutor { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        /// <summary>Comunidad Milpera asignada al joven, o null si todavia no tiene.</summary>
        public int? iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        /// <summary>Municipio de residencia del Perfil del Joven, o null si no lo ha capturado.</summary>
        public string? cDescMunicipio { get; set; }
    }

    /// <summary>
    /// Fila del tablero de distancia residencia-sede: cuanto separa la localidad de
    /// residencia del aprendiz (Anexo B) de su Comunidad Milpera asignada. Solo trae
    /// jovenes con comunidad asignada y Anexo B capturado; sin esos dos datos no hay
    /// nada que calcular y el joven no aparece en la lista. dDistanciaKm sale null
    /// cuando la residencia y la comunidad caen en la misma localidad
    /// (bMismaLocalidad = true) o cuando la localidad de residencia no tiene
    /// coordenadas utilizables en Cat_Localidades.
    /// </summary>
    public class JcfDistanciaResidenciaDTO
    {
        public int iCveAprendiz { get; set; }
        public decimal? dDistanciaKm { get; set; }
        public bool bMismaLocalidad { get; set; }
        /// <summary>
        /// Entre que dos puntos se midio. Las localidades vienen como
        /// "LOCALIDAD, Municipio, Entidad" y son null si la clave no esta en el catalogo.
        /// </summary>
        public string? cNombreComunidad { get; set; }
        public string? cLocalidadComunidad { get; set; }
        public string? cLocalidadResidencia { get; set; }
    }

    /// <summary>
    /// Una causal del catalogo de bajas. Las inactivas no se ofrecen al tecnico:
    /// la clave 24 (baja externa) existe solo para las que registra la reconciliacion.
    /// </summary>
    public class JcfMotivoBajaDTO
    {
        public int iCveMotivoBaja { get; set; }
        public string cDescMotivoBaja { get; set; } = string.Empty;
        public bool bActivo { get; set; }
        /// <summary>La solicitud con este motivo no entra sin un PDF de evidencia.</summary>
        public bool bRequiereEvidencia { get; set; }
    }

    /// <summary>
    /// Dictamen sobre una solicitud de baja. Cubre las tres transiciones manuales del
    /// ciclo (verificar y devolver, del enlace estatal; tramitar, de la encargada):
    /// el estatus actual de la solicitud decide cual es valida.
    /// </summary>
    public class JcfDictamenBajaDTO
    {
        public int iCveSolicitudBaja { get; set; }
        public string cDictamen { get; set; } = string.Empty;
        public string? cNota { get; set; }
        public int iCveUsuario { get; set; }
    }

    public class JcfSolicitudBajaDTO
    {
        public int iCveSolicitudBaja { get; set; }
        public int iCveAprendiz { get; set; }
        public string? cNombreAprendiz { get; set; }
        public int iCveMotivoBaja { get; set; }
        public string? cMotivoBaja { get; set; }
        public string? cNotaEnlace { get; set; }
        public string? cMotivoCatalogo { get; set; }
        public string? cObservaciones { get; set; }
        public string? cDescripcion { get; set; }
        public int iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public int? iCveEstado { get; set; }
        public string? cEntidad { get; set; }
        public int iGuardianesTecnico { get; set; }
        public int iCupoMaximoTecnico { get; set; }
        public string? cEstatusDictamen { get; set; }
        public string? cEstatusUltimaCarga { get; set; }
        public bool bAnexoBCompleto { get; set; }
        public DateTime dFechaSolicitud { get; set; }
        public DateTime? dFechaEvento { get; set; }
        public DateTime? dFechaPrimeraSolicitud { get; set; }
        public bool bEsBajaExterna { get; set; }
        /// <summary>Id del PDF de evidencia en el almacenamiento; nulo si el motivo no la pidio.</summary>
        public string? cFileIdEvidencia { get; set; }
        public string? cNombreArchivoEvidencia { get; set; }
        public string? cFolioAprendiz { get; set; }
        public string? cFolioTutor { get; set; }
    }

    /// <summary>
    /// Una baja ya cerrada por la reconciliacion. bEsBajaExterna distingue las que
    /// vinieron del flujo de solicitud de las que apenas aparecieron en el archivo.
    /// </summary>
    public class JcfBajaConfirmadaDTO
    {
        public int iCveSolicitudBaja { get; set; }
        public int iCveAprendiz { get; set; }
        public string? cNombreAprendiz { get; set; }
        public string? cCURP { get; set; }
        public string? cMotivoBaja { get; set; }
        public string? cDescripcion { get; set; }
        public bool bEsBajaExterna { get; set; }
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public int? iCveEstado { get; set; }
        public string? cEntidad { get; set; }
        public DateTime? dFechaSolicitud { get; set; }
        public DateTime? dFechaConfirmacion { get; set; }
    }

    /// <summary>
    /// Solicitud que el enlace regreso al tecnico. Solo lleva lo que el tecnico necesita
    /// para entender por que se la devolvieron y volver a levantarla.
    /// </summary>
    public class JcfDevueltaDTO
    {
        public int iCveSolicitudBaja { get; set; }
        public int iCveAprendiz { get; set; }
        public string? cNombreAprendiz { get; set; }
        public string? cMotivoBaja { get; set; }
        public string? cNotaEnlace { get; set; }
        public DateTime? dFechaSolicitud { get; set; }
    }

    /// <summary>
    /// Lo que el tecnico tiene pendiente de atender. Son conteos derivados de datos que
    /// ya existen, no un buzon: los Avisos del sistema son comunicados globales que
    /// publica el administrador y no sirven para esto.
    /// </summary>
    public class JcfNovedadesTecnicoDTO
    {
        public int iDevueltas { get; set; }
        public int iAltasNuevas { get; set; }
        public int iBajasConfirmadas { get; set; }
        public List<JcfDevueltaDTO> devueltas { get; set; } = new List<JcfDevueltaDTO>();
    }

    public class JcfResumenBajasDTO
    {
        public int iSolicitadas { get; set; }
        public int iVerificadas { get; set; }
        public int iTramitadasPendientes { get; set; }
        public int iConfirmadas { get; set; }
        public int iDevueltas { get; set; }
        public int iAntiguedadMaxDias { get; set; }
        public int iCanceladas { get; set; }
    }

    public class JcfMotivoConteoDTO
    {
        public string cMotivo { get; set; } = string.Empty;
        public int iConteo { get; set; }
    }

    public class JcfEntidadResumenDTO
    {
        public string cEntidad { get; set; } = string.Empty;
        public int iGuardianes { get; set; }
        public decimal dCupoUsadoPct { get; set; }
        public decimal dAnexoBPct { get; set; }
        public int iBajasPendientes { get; set; }
    }

    /// <summary>
    /// Desglose del perfil sobre los jóvenes con Anexo B al 100 %. Cada porcentaje tiene su
    /// propia base: madres solteras sobre mujeres, sede distinta sobre quienes tienen comunidad.
    /// Los conteos viajan para que la pantalla diga "x de y" y no solo el porcentaje.
    /// </summary>
    public class JcfPerfilAgregadoDTO
    {
        public int iPerfilesCompletos { get; set; }
        public int iLenguaIndigena { get; set; }
        public int iEscolaridadSuperior { get; set; }
        public int iMujeres { get; set; }
        public int iMadresSolteras { get; set; }
        public int iConSede { get; set; }
        public int iSedeDistinta { get; set; }
        public decimal dLenguaIndigenaPct { get; set; }
        public decimal dEscolaridadSuperiorPct { get; set; }
        public decimal dMadresSolterasPct { get; set; }
        public decimal dSedeDistintaPct { get; set; }
    }

    public class JcfTableroNacionalDTO
    {
        public int iTotalAprendices { get; set; }
        public int iTotalTutores { get; set; }
        public int iTotalBajasProcesadas { get; set; }
        public int iExcepcionesPendientes { get; set; }
        public string? dFechaCorte { get; set; }
        [JsonPropertyName("bajas")]
        public JcfResumenBajasDTO bajas { get; set; } = new();
        [JsonIgnore]
        public JcfResumenBajasDTO oBajas { get => bajas; set => bajas = value; }
        [JsonPropertyName("motivosFrecuentes")]
        public List<JcfMotivoConteoDTO> motivosFrecuentes { get; set; } = new();
        [JsonIgnore]
        public List<JcfMotivoConteoDTO> lstMotivosFrecuentes { get => motivosFrecuentes; set => motivosFrecuentes = value; }
        [JsonPropertyName("porEntidad")]
        public List<JcfEntidadResumenDTO> porEntidad { get; set; } = new();
        [JsonIgnore]
        public List<JcfEntidadResumenDTO> lstPorEntidad { get => porEntidad; set => porEntidad = value; }
        [JsonPropertyName("perfilAgregado")]
        public JcfPerfilAgregadoDTO perfilAgregado { get; set; } = new();
        [JsonIgnore]
        public JcfPerfilAgregadoDTO oPerfilAgregado { get => perfilAgregado; set => perfilAgregado = value; }
        [JsonPropertyName("gruposEdad")]
        public List<JcfGrupoEdadDTO> gruposEdad { get; set; } = new();
        [JsonIgnore]
        public List<JcfGrupoEdadDTO> lstGruposEdad { get => gruposEdad; set => gruposEdad = value; }
    }

    /// <summary>
    /// Jóvenes activos de un grupo de edad, por sexo. Ambos salen del CURP: no se guardan
    /// en ninguna tabla. Grupos de 5 años salvo 25-30, que cierra en el límite de JCF
    /// (30 inclusive); "Más de 30" (iOrden 31) son jóvenes fuera de rango.
    /// </summary>
    public class JcfGrupoEdadDTO
    {
        public string cGrupoEdad { get; set; } = "";
        public int iOrden { get; set; }
        public int iHombres { get; set; }
        public int iMujeres { get; set; }
    }

    public class JcfBajasPorAntiguedadDTO
    {
        public int iDe0a7Dias { get; set; }
        public int iDe8a14Dias { get; set; }
        public int iDe15a21Dias { get; set; }
        public int iMayor21Dias { get; set; }
    }

    public class JcfTableroEnlaceDTO
    {
        public string? cEntidad { get; set; }
        public int iTecnicosActivos { get; set; }
        public int iBajasPendientesRevision { get; set; }
        public decimal dPadronValidadosPct { get; set; }
        public decimal dAnexoBCompletitudPct { get; set; }
        public JcfBajasPorAntiguedadDTO bajasPorAntiguedad { get; set; } = new();
        [JsonPropertyName("motivosFrecuentes")]
        public List<JcfMotivoConteoDTO> motivosFrecuentes { get; set; } = new();
        [JsonIgnore]
        public List<JcfMotivoConteoDTO> lstMotivosFrecuentes { get => motivosFrecuentes; set => motivosFrecuentes = value; }
    }

    /// <summary>
    /// Expediente Anexo B ("Perfil del Guardián") de un aprendiz.
    ///
    /// Tres bloques que el formulario trata distinto:
    ///
    ///   CAPTURABLES - lo único que el request escribe. Todo opcional salvo iCveAprendiz,
    ///                 y sobre esto se mide el avance.
    ///   DERIVADOS   - identidad, contacto y sede. Viven en jcf.JCF_AprendicesMaster y en
    ///                 la Comunidad Milpera asignada; viajan de solo lectura para que la
    ///                 pantalla los muestre sin pedir otra llamada. Lo que llegue en ellos
    ///                 dentro de un request se ignora.
    ///   CALCULADOS  - el porcentaje y las fechas los pone el servidor.
    ///
    /// Los cinco campos de catálogo guardan la clave y no la descripción, como el resto de
    /// REDABI: dbo.REDABI_GuardarProductor recibe @iCveLenguaIndigena y @iCvePuebloIndigena.
    /// </summary>
    public class JcfAnexoBDTO
    {
        public int iCveAprendiz { get; set; }

        // ── Capturables ──────────────────────────────────────────────────────────
        public int? iCveEntidadNacimiento { get; set; }
        public int? iCveEntidadResidencia { get; set; }
        public int? iCveMunicipioResidencia { get; set; }
        /// <summary>Clave INEGI de la localidad (Cat_Localidades.CVE_LOC), no su nombre.</summary>
        public string? cLocalidadResidencia { get; set; }

        /// <summary>Compuerta de iCvePuebloIndigena: si no es true, la clave se guarda en null.</summary>
        public bool? bPuebloIndigena { get; set; }
        public int? iCvePuebloIndigena { get; set; }
        /// <summary>Compuerta de iCveLenguaIndigena y cVarianteLengua.</summary>
        public bool? bHablaLenguaIndigena { get; set; }
        public int? iCveLenguaIndigena { get; set; }
        public string? cVarianteLengua { get; set; }
        /// <summary>Solo aplica si cSexo es "M". El servidor lo fuerza a null en cualquier otro caso.</summary>
        public bool? bEsMadreSoltera { get; set; }

        public int? iCveGradoAcademico { get; set; }
        public int? iCveEstatusAcademico { get; set; }
        public string? cPerfilCarrera { get; set; }
        public int? iCveEntidadUniversidad { get; set; }
        public int? iCveUniversidad { get; set; }
        /// <summary>Nombre libre de la universidad cuando no está en el catálogo. Excluyente con iCveUniversidad: si viene la clave, el SP lo limpia.</summary>
        public string? cOtraUniversidad { get; set; }

        // ── Derivados, de solo lectura ───────────────────────────────────────────
        /// <summary>Nombre completo tal como viene del archivo de la STPS, sin separar.</summary>
        public string? cNombre { get; set; }
        public string? cCURP { get; set; }
        /// <summary>"H" o "M", de la posición 11 del CURP. Decide si aplica bEsMadreSoltera.</summary>
        public string? cSexo { get; set; }
        public string? cTelefono { get; set; }
        public string? cCorreo { get; set; }
        public DateTime? dFechaInicio { get; set; }

        public int? iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public int? iCveEntidadBase { get; set; }
        public int? iCveMunicipioBase { get; set; }
        /// <summary>Clave INEGI de la localidad de la comunidad asignada.</summary>
        public string? cLocalidadBase { get; set; }

        // ── Calculados por el servidor ───────────────────────────────────────────
        public decimal dPorcentajeAnexoB { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }

    public enum JcfEstatusOperativo
    {
        CARGADO,
        MEMORIA_APLICADA,
        EXCEPCION,
        ASIGNADO,
        ACEPTADO,
        RECHAZADO,
        BAJA
    }

    /// <summary>Catálogo de entidades federativas para el selector de Estado en carga JCF.</summary>
    public class JcfCatalogoEstadoDTO
    {
        public int iCveEstado { get; set; }
        public string? cNombreEstado { get; set; }
    }

    /// <summary>Detalle de error de layout retornado cuando un Excel no cumple con el formato STPS.</summary>
    public class JcfLayoutErrorDTO
    {
        public string? cNombreArchivo { get; set; }
        public string? cTipoArchivo { get; set; }
        public List<string>? cColumnasEsperadas { get; set; }
        public List<string>? cColumnasEncontradas { get; set; }
        public List<string>? cColumnasFaltantes { get; set; }
    }

    public class JcfPlanDTO
    {
        public int iCvePlan { get; set; }
        public string? cFolioPlan { get; set; }
        public string? cNombrePlan { get; set; }
        public string? cEstatus { get; set; }
        public string? cAreaDesarrollo { get; set; }
        public string? cDias { get; set; }
        public string? cHorario { get; set; }
        public int iVacantes { get; set; }
        public int? iCveTutor { get; set; }
        public string? cNombreTutor { get; set; }
    }

    public class JcfCrearAprendizDTO
    {
        public string? cCURP { get; set; }
        public string? cNombre { get; set; }
        public string? cFolioAprendiz { get; set; }
        public string? cTelefono { get; set; }
        public string? cCorreo { get; set; }
        public string? cSucursal { get; set; }
        public int? iCveTutor { get; set; }
        public int? iCvePlan { get; set; }
        public int? iCveTecnico { get; set; }
        public int? iCveEstado { get; set; }
    }

    public class JcfBajaMasivaDTO
    {
        public List<string>? cListaCURPs { get; set; }
        public string? cMotivoBaja { get; set; }
        public string? cObservaciones { get; set; }
        public int iCveTecnico { get; set; }
    }

    public class JcfRevocarCorreccionDTO
    {
        public string? cCURP { get; set; }
    }

    /// <summary>
    /// Grado académico con la marca de si implica haber pasado por la universidad.
    ///
    /// La marca decide si el Anexo B pide carrera y universidad, y si esos tres campos
    /// entran al denominador del avance. Vive en el catálogo y no clavada en el código
    /// para que el front y el backend lean la misma verdad: con la regla duplicada en los
    /// dos lados, tarde o temprano dejan de coincidir.
    /// </summary>
    public class JcfGradoAcademicoDTO
    {
        public int iCveGradoAcademico { get; set; }
        public string? cDescGradoAcademico { get; set; }
        public bool bRequiereUniversidad { get; set; }
        public bool bActivo { get; set; }
    }

    /// <summary>
    /// Comunidad Milpera candidata para asignar a un aprendiz, tal como la muestra el
    /// selector del técnico en "Mis Jóvenes".
    ///
    /// De la comunidad asignada salen la sede, la entidad, el municipio y la localidad
    /// del Anexo B, y sus coordenadas son un extremo del cálculo de distancia del
    /// tablero, así que no se capturan a mano en el expediente.
    /// </summary>
    public class JcfComunidadOpcionDTO
    {
        public int iCveComunidad { get; set; }
        public string? cNombreComunidad { get; set; }
        public string? cClaveComunidad { get; set; }
        public int iCveEntidadFederativa { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public int iCveMunicipio { get; set; }
        /// <summary>Clave INEGI de la localidad (Cat_Localidades.CVE_LOC), no su nombre.</summary>
        public string? cLocalidad { get; set; }
    }

    public class JcfResolverExcepcionDTO
    {
        public int iCveExcepcion { get; set; }
        public bool bAprobada { get; set; }
    }

    public class JcfAsignarComunidadDTO
    {
        public int iCveAprendiz { get; set; }
        public int? iCveComunidad { get; set; }
    }

    public class JcfDictaminarAsignacionTecnicoDTO
    {
        public int iCveAprendiz { get; set; }
        public bool bAceptado { get; set; }
        public string? cMotivoRechazo { get; set; }
    }
}
