using Microsoft.AspNetCore.Http;
using REDABI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios.Contrato
{
    public interface IJcfService
    {
        Task<List<JcfCargaDTO>> ListarCargasAnterioresAsync();
        Task<bool> ExisteHashCargaAsync(string hash, string tipoArchivo);
        Task<JcfResultadoCargaDTO> ProcesarCargaAsync(string nombreArchivo, string tipoArchivo, string hash, int totalFilas, string fechaCorte, int iCveEstado);
        Task<List<JcfCatalogoEstadoDTO>> ObtenerCatalogoEstadosAsync();
        Task<List<JcfExcepcionDTO>> ListarExcepcionesAsync();
        Task<bool> ResolverExcepcionAsync(int iCveExcepcion, bool bAprobada);
        Task<JcfTableroNacionalDTO> ObtenerTableroNacionalAsync(int? iCveEstado = null, int? iCveMunicipio = null);
        Task<JcfTableroEnlaceDTO> ObtenerTableroEnlaceAsync(int iCveEntidad);
        Task<List<JcfTutorDTO>> ListarPadronTutoresAsync(int? iCveTecnico = null);
        Task<List<JcfPlanDTO>> ListarPadronPlanesAsync();
        Task<bool> CrearTutorAsync(JcfTutorDTO tutor);
        Task<bool> CrearPlanAsync(JcfPlanDTO plan);
        Task<List<JcfAprendizDTO>> ListarPadronTecnicoAsync(int iCveTecnico);
        Task<List<JcfDistanciaResidenciaDTO>> ListarDistanciaResidenciaAsync();
        Task<bool> SolicitarBajaAsync(JcfSolicitudBajaDTO solicitud, IFormFile? evidencia);
        Task<bool> DictaminarBajaAsync(JcfDictamenBajaDTO dictamen);
        Task<bool> ReconciliarCortePadronAsync(int iCveUsuario, int? iCveEstado, bool bConfirmarCierre = false, string fechaCorte = null);
        Task<bool> RegistrarCorreccionManualAsync(string curp, int? iCveTutor, int? iCvePlan, int? iCveTecnico, string motivo);
        Task<bool> DictaminarAsignacionTecnicoAsync(int iCveAprendiz, bool bAceptado, string motivoRechazo, int iCveUsuario);
        Task<bool> CrearAprendizManualAsync(JcfCrearAprendizDTO dto);
        Task<bool> ProcesarBajasMasivasAsync(JcfBajaMasivaDTO dto);
        Task<bool> RevocarCorreccionManualAsync(string curp);
        Task<List<JcfSolicitudBajaDTO>> ListarSolicitudesBajaAsync(int? tecnicoId = null, int? estadoId = null, string? estatus = null);
        Task<List<JcfBajaConfirmadaDTO>> ListarPadronBajasAsync(int? estadoId = null, int? tecnicoId = null, DateTime? desde = null, DateTime? hasta = null);
        Task<JcfNovedadesTecnicoDTO> ObtenerNovedadesTecnicoAsync(int iCveTecnico);
        Task<List<JcfMotivoBajaDTO>> ObtenerCatalogoMotivoBajaAsync(bool bSoloActivos = true);
        Task<int> GuardarMotivoBajaAsync(int? iCveMotivoBaja, JcfMotivoBajaDTO motivo);
        Task<JcfAnexoBDTO> ObtenerAnexoBAsync(int aprendizId);
        Task<decimal> GuardarAnexoBAsync(JcfAnexoBDTO dto, int iCveUsuario);
        Task<bool> EliminarTutorAsync(int iCveTutor);
        Task<bool> ActualizarTutorAsync(JcfTutorDTO tutor);
        Task<bool> EliminarPlanAsync(int iCvePlan);
        Task<bool> ActualizarPlanAsync(JcfPlanDTO plan);
        Task<bool> EliminarAprendizAsync(int iCveAprendiz, int iCveUsuario);
        Task<List<JcfCargaDTO>> ListarSnapshotsOficialesAsync();
        Task<JcfCargaDTO> ObtenerDetalleSnapshotAsync(int iCveSnapshot);
        Task<bool> LimpiarBorradorStagingAsync();
        Task<bool> EliminarSnapshotAsync(int iCveSnapshot, int iCveUsuario);
        Task<bool> RestaurarSnapshotAsync(int iCveSnapshot);
        Task<bool> AsignarComunidadAsync(int iCveAprendiz, int? iCveComunidad, int iCveUsuario);
        Task<List<JcfComunidadOpcionDTO>> ListarComunidadesDelTecnicoAsync(int iCveTecnico);
        Task<List<JcfGradoAcademicoDTO>> ObtenerCatalogoGradoAcademicoAsync(bool bSoloActivos = true);
    }
}
