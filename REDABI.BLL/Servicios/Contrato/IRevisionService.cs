using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IRevisionService
    {
        Task<REDABI_RevisionListaDTO> ObtenerLista(int idUsuario, string? cPestana, int? idEntidad, int? idMunicipio, int? idTecnico, int? idZona, int? idRevisor, string? cBusqueda, int iPagina, int iTamPagina);
        Task<REDABI_RevisionDetalleDTO> ObtenerDetalle(int idUsuario, int idComunidad);
        Task<List<REDABI_RevisionEdicionDTO>> ObtenerEdicionPermitida(int idUsuario, int idComunidad);
        Task<string?> MarcarRenglon(int idUsuario, REDABI_RevisionRenglonMarcarDTO modelo);
        Task<object> CrearObservacion(int idUsuario, REDABI_RevisionCrearObservacionDTO modelo);
        Task<bool> Dictaminar(int idUsuario, int idObservacion, REDABI_RevisionDictaminarDTO modelo);
        Task<bool> RegistrarConsultaDocumento(int idUsuario, int? idRol, REDABI_RevisionConsultaDocumentoDTO modelo, string? cIP, string? cUserAgent);
        Task<string> Aprobar(int idUsuario, int idComunidad);
        Task<int> MandarCorreccion(int idUsuario, int idComunidad);
        Task<string?> QuitarObservacion(int idUsuario, int idObservacion);
        Task<int> EnviarCorreccion(int idUsuario, int idComunidad);
        Task<int> Enviar(int idUsuario, int idComunidad);
        Task<bool> Retirar(int idUsuario, int idComunidad);
        Task<REDABI_RevisionBandejaDTO> ObtenerBandeja(int idUsuario);
        Task<REDABI_RevisionAsignarResultadoDTO> AsignarLote(int idUsuario, REDABI_RevisionAsignarLoteDTO modelo);
        Task<List<REDABI_RevisionSeguimientoDTO>> ObtenerSeguimiento(int idUsuario, System.DateTime? dFecha);
        Task<REDABI_RevisionCorteDTO> ObtenerCorte(int idUsuario);
        Task<REDABI_RevisionCorteDTO> GuardarCorte(int idUsuario, REDABI_RevisionCorteGuardarDTO modelo);
        Task<REDABI_RevisionAperturasDTO> ObtenerAperturas(int idUsuario, int idComunidad);
        Task<object> AbrirApertura(int idUsuario, REDABI_RevisionAperturaAbrirDTO modelo);
        Task<bool> CerrarApertura(int idUsuario, int idApertura);
        Task<REDABI_RevisionReporteDTO> ObtenerReporte(int idUsuario);
        Task<REDABI_AsignacionTecnicosDTO> ObtenerTecnicosCZ(int idEntidad);
        Task<int> GuardarTecnicosCZ(int idUsuarioCZ, REDABI_AsignacionGuardarDTO modelo, int idUsuarioRegistro);
        Task<REDABI_RevisionFiltrosDTO> ObtenerFiltros(int idUsuario, int idEntidad);
        Task<REDABI_NotificacionesCampanaDTO> ObtenerNotificaciones(int idUsuario, int idRol, int? idTecnico, int? idEntidad);
        Task<object> GuardarPersonasProductoras(int idUsuario, REDABI_RevisionGuardarProductoresDTO modelo);
        Task<byte[]> GenerarExcelAvanzaDia(int idUsuario, System.DateTime fecha, System.DateTime? fechaFin = null);
        Task<byte[]> GenerarExcelNoAvanzaDia(int idUsuario, System.DateTime fecha, System.DateTime? fechaFin = null);
    }
}
