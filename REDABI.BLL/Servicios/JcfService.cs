using Microsoft.AspNetCore.Http;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class JcfService : IJcfService
    {
        private readonly IJcfRepository _repo;
        private readonly IGoogleDriveService _googleDriveService;

        public JcfService(IJcfRepository repo, IGoogleDriveService googleDriveService)
        {
            _repo = repo;
            _googleDriveService = googleDriveService;
        }

        public Task<List<JcfCargaDTO>> ListarCargasAnterioresAsync() => _repo.ListarCargasAnterioresAsync();
        public Task<bool> ExisteHashCargaAsync(string hash, string tipoArchivo) => _repo.ExisteHashCargaAsync(hash, tipoArchivo);
        public Task<JcfResultadoCargaDTO> ProcesarCargaAsync(string nombreArchivo, string tipoArchivo, string hash, int totalFilas, string fechaCorte, int iCveEstado) => _repo.ProcesarCargaAsync(nombreArchivo, tipoArchivo, hash, totalFilas, fechaCorte, iCveEstado);
        public Task<List<JcfCatalogoEstadoDTO>> ObtenerCatalogoEstadosAsync() => _repo.ObtenerCatalogoEstadosAsync();
        public Task<List<JcfExcepcionDTO>> ListarExcepcionesAsync() => _repo.ListarExcepcionesAsync();
        public Task<bool> ResolverExcepcionAsync(int iCveExcepcion, bool bAprobada) => _repo.ResolverExcepcionAsync(iCveExcepcion, bAprobada);
        public Task<JcfTableroNacionalDTO> ObtenerTableroNacionalAsync(int? iCveEstado = null, int? iCveMunicipio = null) => _repo.ObtenerTableroNacionalAsync(iCveEstado, iCveMunicipio);
        public Task<JcfTableroEnlaceDTO> ObtenerTableroEnlaceAsync(int iCveEntidad) => _repo.ObtenerTableroEnlaceAsync(iCveEntidad);
        public Task<List<JcfTutorDTO>> ListarPadronTutoresAsync(int? iCveTecnico = null) => _repo.ListarPadronTutoresAsync(iCveTecnico);
        public Task<List<JcfPlanDTO>> ListarPadronPlanesAsync() => _repo.ListarPadronPlanesAsync();
        public Task<bool> CrearTutorAsync(JcfTutorDTO tutor) => _repo.CrearTutorAsync(tutor);
        public Task<bool> CrearPlanAsync(JcfPlanDTO plan) => _repo.CrearPlanAsync(plan);
        public Task<List<JcfAprendizDTO>> ListarPadronTecnicoAsync(int iCveTecnico) => _repo.ListarPadronTecnicoAsync(iCveTecnico);
        public Task<List<JcfDistanciaResidenciaDTO>> ListarDistanciaResidenciaAsync() => _repo.ListarDistanciaResidenciaAsync();
        public Task<bool> DictaminarBajaAsync(JcfDictamenBajaDTO dictamen) => _repo.DictaminarBajaAsync(dictamen);
        public Task<bool> ReconciliarCortePadronAsync(int iCveUsuario, int? iCveEstado, bool bConfirmarCierre = false, string fechaCorte = null) => _repo.ReconciliarCortePadronAsync(iCveUsuario, iCveEstado, bConfirmarCierre, fechaCorte);
        public Task<bool> RegistrarCorreccionManualAsync(string curp, int? iCveTutor, int? iCvePlan, int? iCveTecnico, string motivo) => _repo.RegistrarCorreccionManualAsync(curp, iCveTutor, iCvePlan, iCveTecnico, motivo);
        public Task<bool> DictaminarAsignacionTecnicoAsync(int iCveAprendiz, bool bAceptado, string motivoRechazo, int iCveUsuario) => _repo.DictaminarAsignacionTecnicoAsync(iCveAprendiz, bAceptado, motivoRechazo, iCveUsuario);
        public Task<bool> CrearAprendizManualAsync(JcfCrearAprendizDTO dto) => _repo.CrearAprendizManualAsync(dto);
        public Task<bool> ProcesarBajasMasivasAsync(JcfBajaMasivaDTO dto) => _repo.ProcesarBajasMasivasAsync(dto);
        public Task<bool> RevocarCorreccionManualAsync(string curp) => _repo.RevocarCorreccionManualAsync(curp);
        public Task<List<JcfSolicitudBajaDTO>> ListarSolicitudesBajaAsync(int? tecnicoId = null, int? estadoId = null, string? estatus = null) => _repo.ListarSolicitudesBajaAsync(tecnicoId, estadoId, estatus);
        public Task<List<JcfBajaConfirmadaDTO>> ListarPadronBajasAsync(int? estadoId = null, int? tecnicoId = null, DateTime? desde = null, DateTime? hasta = null) => _repo.ListarPadronBajasAsync(estadoId, tecnicoId, desde, hasta);
        public Task<JcfNovedadesTecnicoDTO> ObtenerNovedadesTecnicoAsync(int iCveTecnico) => _repo.ObtenerNovedadesTecnicoAsync(iCveTecnico);
        public Task<List<JcfMotivoBajaDTO>> ObtenerCatalogoMotivoBajaAsync(bool bSoloActivos = true) => _repo.ObtenerCatalogoMotivoBajaAsync(bSoloActivos);
        public Task<int> GuardarMotivoBajaAsync(int? iCveMotivoBaja, JcfMotivoBajaDTO motivo) => _repo.GuardarMotivoBajaAsync(iCveMotivoBaja, motivo);
        public Task<JcfAnexoBDTO> ObtenerAnexoBAsync(int aprendizId) => _repo.ObtenerAnexoBAsync(aprendizId);
        public Task<decimal> GuardarAnexoBAsync(JcfAnexoBDTO dto, int iCveUsuario) => _repo.GuardarAnexoBAsync(dto, iCveUsuario);
        public Task<bool> EliminarTutorAsync(int iCveTutor) => _repo.EliminarTutorAsync(iCveTutor);
        public Task<bool> ActualizarTutorAsync(JcfTutorDTO tutor) => _repo.ActualizarTutorAsync(tutor);
        public Task<bool> EliminarPlanAsync(int iCvePlan) => _repo.EliminarPlanAsync(iCvePlan);
        public Task<bool> ActualizarPlanAsync(JcfPlanDTO plan) => _repo.ActualizarPlanAsync(plan);
        public Task<bool> EliminarAprendizAsync(int iCveAprendiz, int iCveUsuario) => _repo.EliminarAprendizAsync(iCveAprendiz, iCveUsuario);
        public Task<List<JcfCargaDTO>> ListarSnapshotsOficialesAsync() => _repo.ListarSnapshotsOficialesAsync();
        public Task<JcfCargaDTO> ObtenerDetalleSnapshotAsync(int iCveSnapshot) => _repo.ObtenerDetalleSnapshotAsync(iCveSnapshot);
        public Task<bool> LimpiarBorradorStagingAsync() => _repo.LimpiarBorradorStagingAsync();
        public Task<bool> EliminarSnapshotAsync(int iCveSnapshot, int iCveUsuario) => _repo.EliminarSnapshotAsync(iCveSnapshot, iCveUsuario);
        public Task<bool> RestaurarSnapshotAsync(int iCveSnapshot) => _repo.RestaurarSnapshotAsync(iCveSnapshot);
        public Task<bool> AsignarComunidadAsync(int iCveAprendiz, int? iCveComunidad, int iCveUsuario) => _repo.AsignarComunidadAsync(iCveAprendiz, iCveComunidad, iCveUsuario);
        public Task<List<JcfComunidadOpcionDTO>> ListarComunidadesDelTecnicoAsync(int iCveTecnico) => _repo.ListarComunidadesDelTecnicoAsync(iCveTecnico);
        public Task<List<JcfGradoAcademicoDTO>> ObtenerCatalogoGradoAcademicoAsync(bool bSoloActivos = true) => _repo.ObtenerCatalogoGradoAcademicoAsync(bSoloActivos);

        // ==================== EVIDENCIA DE BAJA ====================

        private const long TamanoMaximoEvidencia = 5 * 1024 * 1024;

        /// <summary>
        /// Si la solicitud trae PDF, se valida y se guarda antes de llamar al SP, que es quien
        /// decide si el motivo lo exigia (51005). Si el SP rechaza la solicitud por cualquier
        /// motivo, el archivo ya subido se borra: sin esto quedarian PDFs huerfanos en Drive
        /// cada vez que un tecnico reintenta una baja que ya estaba en tramite.
        /// </summary>
        public async Task<bool> SolicitarBajaAsync(JcfSolicitudBajaDTO solicitud, IFormFile? evidencia)
        {
            // El DTO llega del formulario: un fileId escrito a mano no cuenta como evidencia.
            solicitud.cFileIdEvidencia = null;
            solicitud.cNombreArchivoEvidencia = null;

            if (string.IsNullOrWhiteSpace(solicitud.cDescripcion))
                throw new InvalidOperationException("La descripción de la baja es obligatoria.");
            solicitud.cDescripcion = solicitud.cDescripcion.Trim();

            if (evidencia == null || evidencia.Length == 0)
                return await _repo.SolicitarBajaAsync(solicitud);

            await ValidarEvidenciaPdfAsync(evidencia);

            solicitud.cNombreArchivoEvidencia = Path.GetFileName(evidencia.FileName);
            solicitud.cFileIdEvidencia = await GuardarEvidenciaBajaAsync(evidencia, solicitud.iCveAprendiz);

            try
            {
                return await _repo.SolicitarBajaAsync(solicitud);
            }
            catch
            {
                await EliminarEvidenciaBajaAsync(solicitud.cFileIdEvidencia);
                throw;
            }
        }

        /// <summary>
        /// Por normativa los documentos son PDF: se revisa la firma %PDF- del contenido y no
        /// la extension, que el navegador deja cambiar a mano.
        /// </summary>
        private static async Task ValidarEvidenciaPdfAsync(IFormFile evidencia)
        {
            if (evidencia.Length > TamanoMaximoEvidencia)
                throw new InvalidOperationException("La evidencia no puede pasar de 5 MB.");

            var firma = new byte[5];
            using (var stream = evidencia.OpenReadStream())
            {
                int leidos = await stream.ReadAsync(firma, 0, firma.Length);
                if (leidos < firma.Length || System.Text.Encoding.ASCII.GetString(firma) != "%PDF-")
                    throw new InvalidOperationException("La evidencia debe ser un archivo PDF.");
            }
        }

        /// <summary>
        /// Sube el PDF de evidencia a la carpeta de Drive y devuelve el fileId con el que
        /// después se descarga desde GET Documentos/DescargarDocumento/{fileId}/{fileName}.
        /// </summary>
        private async Task<string> GuardarEvidenciaBajaAsync(IFormFile evidencia, int iCveAprendiz)
        {
            if (_googleDriveService == null)
                throw new InvalidOperationException("El servicio de almacenamiento no está disponible.");

            string newFileName = $"JCF_Baja_{iCveAprendiz}_{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(evidencia.FileName)}";
            // Unidad / carpeta compartida de almacenamiento para JCF
            string parentFolderId = "0AD9_56aRffD7Uk9PVA";
            return await _googleDriveService.SubirArchivoEnSubcarpeta(evidencia, parentFolderId, "JCF_Evidencias_Baja", newFileName);
        }

        /// <summary>
        /// Borra el PDF subido cuando el SP rechaza la solicitud para evitar archivos huérfanos.
        /// </summary>
        private async Task EliminarEvidenciaBajaAsync(string? cFileId)
        {
            if (string.IsNullOrWhiteSpace(cFileId) || _googleDriveService == null) return;
            try
            {
                await _googleDriveService.EliminarArchivo(cFileId);
            }
            catch
            {
                // Reversión silenciosa
            }
        }
    }
}
