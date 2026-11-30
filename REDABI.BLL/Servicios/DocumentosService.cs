using REDABI.DTO;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.Repositorios;
using REDABI.DAL.Repositorios.Contrato;
using REDABI.Model.DTO;
using REDABI.Utility;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace REDABI.BLL.Servicios
{
    public class DocumentosService : IDocumentosService
    {
        private readonly IDocumentosRepository _documentosRepo;
        private readonly IGoogleDriveService _googleDriveService;
        private readonly IFileCompressorService _fileCompressorService;
        private readonly IPdfValidationService _pdfValidationService;
        private readonly IProductorRepository _productorRepository;

        public DocumentosService(
            IDocumentosRepository documentosRepo,
            IGoogleDriveService googleDriveService,
            IFileCompressorService fileCompressorService,
            IPdfValidationService pdfValidationService,
            IProductorRepository productorRepository)
        {
            _documentosRepo = documentosRepo;
            _googleDriveService = googleDriveService;
            _fileCompressorService = fileCompressorService;
            _pdfValidationService = pdfValidationService;
            _productorRepository = productorRepository;
        }

        public async Task<List<REDABI_CatTipoDocumentoDTO>> ListarTiposDocumento()
        {
            return await _documentosRepo.ListarTiposDocumento();
        }

        public async Task<List<REDABI_Productor_DocumentoDTO>> ListarDocumentosProductor(int iCveProductor)
        {
            return await _documentosRepo.ListarDocumentosProductor(iCveProductor);
        }

        public async Task<object> SubirDocumentoProductor(IFormFile file, int iCveProductor, string curp, int iCveTipoDocumento, int iCveUsuario)
        {
            if (file == null || file.Length == 0)
                throw new Exception("El archivo es inválido o está vacío");

            var resValidacion = _pdfValidationService.ValidarDocumentoProductor(file, iCveTipoDocumento, curp);
            if (!resValidacion.EsValido)
                throw new InvalidOperationException(resValidacion.Mensaje);

            if (!await _documentosRepo.EsEdicionPermitida(null, "PRODUCTOR_DOC", iCveProductor, iCveTipoDocumento))
                throw new InvalidOperationException("La comunidad está en revisión: la subida o edición de documentos de comités está bloqueada.");

            using var compressedStream = await _fileCompressorService.CompressFileAsync(file);

            var tipos = await _documentosRepo.ListarTiposDocumento();
            var tipoDoc = tipos.Find(t => t.iCveTipoDocumento == iCveTipoDocumento);
            string abreviatura = tipoDoc?.cAbreviatura ?? iCveTipoDocumento.ToString();

            string extension = Path.GetExtension(file.FileName);
            string newFileName = $"{curp}_{abreviatura}{extension}";

            var (folderIdProductor, _) = await _documentosRepo.ObtenerCarpetasDriveActivas();
            string fileId = await _googleDriveService.SubirArchivoStream(compressedStream, folderIdProductor, newFileName, file.ContentType);

            int idDoc = await _documentosRepo.InsertarDocumentoProductor(
                iCveProductor, iCveTipoDocumento, fileId, newFileName, iCveUsuario);

            return new
            {
                iCveProductorDocumento = idDoc,
                fileId,
                hashSha256 = resValidacion.HashSha256,
                validacionAutomatica = new
                {
                    esValido = resValidacion.EsValido,
                    codigo = resValidacion.Codigo,
                    mensaje = resValidacion.Mensaje,
                    esDocumentoEscaneado = resValidacion.EsDocumentoEscaneado
                }
            };
        }

        public async Task<Stream> DescargarDocumento(string fileId)
        {
            return await _googleDriveService.DescargarArchivo(fileId);
        }

        public async Task<bool> EliminarDocumentoProductor(int iCveProductorDocumento, string fileId)
        {
            if (!await _documentosRepo.EsEdicionPermitidaDocProductor(iCveProductorDocumento))
                throw new InvalidOperationException("La comunidad está en revisión: la eliminación de documentos de comités está bloqueada.");

            await _documentosRepo.EliminarDocumentoProductor(iCveProductorDocumento);
            await _googleDriveService.EliminarArchivo(fileId);
            return true;
        }

        public async Task<(byte[] Bytes, string Curp)> DescargarZipProductor(int iCveProductor, int? entidadFiltro, bool esNC)
        {
            string curp = "";
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var prodData = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_REDABI_Productor_ObtenerDetalle",
                    new { iCveProductor },
                    commandType: System.Data.CommandType.StoredProcedure);

                if (prodData == null)
                    throw new KeyNotFoundException("Productor no encontrado.");

                if (!esNC && entidadFiltro.HasValue && (int)prodData.iCveEntidadFederativa != entidadFiltro.Value)
                    throw new UnauthorizedAccessException("Acceso denegado: el productor no pertenece a su entidad federativa asignada.");

                curp = (string)prodData.cCURP;
            }
            if (string.IsNullOrEmpty(curp)) curp = iCveProductor.ToString();

            var documentos = await _documentosRepo.ListarDocumentosProductor(iCveProductor);
            if (documentos == null || documentos.Count == 0)
                throw new KeyNotFoundException("No hay documentos para este productor.");

            var fileResults = new ConcurrentBag<(string safeName, byte[] content)>();
            var semaphore = new System.Threading.SemaphoreSlim(5);

            var downloadTasks = documentos.Select(async doc =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var stream = await _googleDriveService.DescargarArchivo(doc.cGoogleDriveFileId);
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);

                    string rawName = doc.cNombreOriginalArchivo ?? $"documento_{doc.iCveProductorDocumento}.pdf";
                    string safeName = Path.GetFileName(rawName);
                    fileResults.Add((safeName, ms.ToArray()));
                }
                catch { }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(downloadTasks);

            using var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var (safeName, content) in fileResults)
                {
                    var entry = archive.CreateEntry(safeName, CompressionLevel.Fastest);
                    using var entryStream = entry.Open();
                    await entryStream.WriteAsync(content, 0, content.Length);
                }
            }

            return (zipStream.ToArray(), curp);
        }

        public async Task<List<REDABI_CatTipoDocumentoComunidadDTO>> ListarTiposDocumentoComunidad()
        {
            return await _documentosRepo.ListarTiposDocumentoComunidad();
        }

        public async Task<List<REDABI_Comunidad_DocumentoDTO>> ListarDocumentosComunidad(int iCveComunidad)
        {
            return await _documentosRepo.ListarDocumentosComunidad(iCveComunidad);
        }

        public async Task<object> SubirDocumentoComunidad(IFormFile file, int iCveComunidad, string claveComunidad, int iCveTipoDocumentoComunidad, int iCveUsuario)
        {
            if (file == null || file.Length == 0)
                throw new Exception("El archivo es inválido o está vacío");

            var resValidacion = _pdfValidationService.ValidarDocumentoComunidad(file, iCveTipoDocumentoComunidad);
            if (!resValidacion.EsValido)
                throw new InvalidOperationException(resValidacion.Mensaje);

            if (!await _documentosRepo.EsEdicionPermitida(iCveComunidad, "COMUNIDAD_DOC", iCveComunidad, iCveTipoDocumentoComunidad))
                throw new InvalidOperationException("La comunidad está en revisión: la subida o edición de este documento está bloqueada.");

            var tipos = await _documentosRepo.ListarTiposDocumentoComunidad();
            var tipoDoc = tipos.Find(t => t.iCveTipoDocumentoComunidad == iCveTipoDocumentoComunidad);
            string abreviatura = tipoDoc?.cAbreviatura ?? iCveTipoDocumentoComunidad.ToString();

            string extension = Path.GetExtension(file.FileName);
            string newFileName = $"{claveComunidad}_{abreviatura}{extension}";

            var (_, folderIdComunidad) = await _documentosRepo.ObtenerCarpetasDriveActivas();
            string fileId = await _googleDriveService.SubirArchivo(file, folderIdComunidad, newFileName);

            int idDoc = await _documentosRepo.InsertarDocumentoComunidad(
                iCveComunidad, iCveTipoDocumentoComunidad, fileId, newFileName, iCveUsuario);

            return new
            {
                iCveComunidadDocumento = idDoc,
                fileId,
                hashSha256 = resValidacion.HashSha256,
                validacionAutomatica = new
                {
                    esValido = resValidacion.EsValido,
                    codigo = resValidacion.Codigo,
                    mensaje = resValidacion.Mensaje,
                    esDocumentoEscaneado = resValidacion.EsDocumentoEscaneado
                }
            };
        }

        public async Task<bool> EliminarDocumentoComunidad(int iCveComunidadDocumento, string fileId)
        {
            if (!await _documentosRepo.EsEdicionPermitidaDocComunidad(iCveComunidadDocumento))
                throw new InvalidOperationException("La comunidad está en revisión: la eliminación de este documento está bloqueada.");

            await _documentosRepo.EliminarDocumentoComunidad(iCveComunidadDocumento);
            await _googleDriveService.EliminarArchivo(fileId);
            return true;
        }

        public async Task<(byte[] Bytes, string Clave)> DescargarZipComunidad(int iCveComunidad, int? entidadFiltro, int? tecnicoFiltro, bool esNC)
        {
            string clave = "";
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                var comData = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.REDABI_Comunidades_Detalle",
                    new { iCveComunidad },
                    commandType: System.Data.CommandType.StoredProcedure);

                if (comData == null)
                    throw new KeyNotFoundException("Comunidad no encontrada.");

                if (!esNC)
                {
                    if (entidadFiltro.HasValue && (int)comData.iCveEntidadFederativa != entidadFiltro.Value)
                        throw new UnauthorizedAccessException("Acceso denegado: la comunidad no pertenece a su entidad federativa asignada.");
                    if (tecnicoFiltro.HasValue && (int)comData.iCveTecnico != tecnicoFiltro.Value)
                        throw new UnauthorizedAccessException("Acceso denegado: la comunidad no pertenece a su asignación técnica.");
                }

                clave = (string)comData.cClaveComunidad;
            }
            if (string.IsNullOrEmpty(clave)) clave = iCveComunidad.ToString();

            var documentos = await _documentosRepo.ListarDocumentosComunidad(iCveComunidad);
            if (documentos == null || documentos.Count == 0)
                throw new KeyNotFoundException("No hay documentos para esta comunidad.");

            using var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var doc in documentos)
                {
                    try
                    {
                        var fileStream = await _googleDriveService.DescargarArchivo(doc.cGoogleDriveFileId);
                        var entry = archive.CreateEntry(doc.cNombreOriginalArchivo ?? $"documento_{doc.iCveComunidadDocumento}.pdf", CompressionLevel.Fastest);
                        using var entryStream = entry.Open();
                        await fileStream.CopyToAsync(entryStream);
                    }
                    catch { }
                }
            }

            return (zipStream.ToArray(), clave);
        }

        public async Task<REDABI_DashboardRastreoDTO> ObtenerRastreoDocumental(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null)
        {
            return await _documentosRepo.ObtenerRastreoDocumental(iCveTecnico, iCveEntidadFederativa, iCveComunidad, iCveZona);
        }

        public async Task<List<REDABI_CatZonaDTO>> ListarZonasEstado(int? idEntidad)
        {
            if (idEntidad == null || idEntidad <= 0)
                return new List<REDABI_CatZonaDTO>();

            return await _documentosRepo.ListarZonasEstado(idEntidad.Value);
        }

        public async Task<byte[]> DescargarZipRastreo(int? iCveTecnico, int? iCveEntidadFederativa, int? iCveComunidad, int? iCveZona = null)
        {
            var rastreo = await _documentosRepo.ObtenerRastreoDocumental(iCveTecnico, iCveEntidadFederativa, iCveComunidad, iCveZona);
            if (rastreo == null || ((rastreo.Comunidades == null || rastreo.Comunidades.Count == 0) && (rastreo.Productores == null || rastreo.Productores.Count == 0)))
            {
                throw new KeyNotFoundException("No hay expedientes para descargar con los filtros seleccionados.");
            }

            var communitiesList = rastreo.Comunidades ?? new List<REDABI_RastreoComunidadDTO>();
            var producersList = rastreo.Productores ?? new List<REDABI_RastreoProductorDTO>();

            Func<string, string> clean = (string val) =>
            {
                if (string.IsNullOrEmpty(val)) return "";
                foreach (char c in Path.GetInvalidFileNameChars())
                {
                    val = val.Replace(c, '_');
                }
                return val.Trim();
            };

            var semaphore = new System.Threading.SemaphoreSlim(15);
            var downloadItems = new ConcurrentBag<(string EntryPath, byte[] Bytes)>();

            // 1. Descarga paralela de documentos de comunidades
            var comTasks = communitiesList.Select(async com =>
            {
                string entidad = string.IsNullOrEmpty(com.cEntidad) ? "Sin Entidad" : clean(com.cEntidad);
                string curpTecnico = string.IsNullOrEmpty(com.cCurpTecnico) ? "Sin Tecnico" : clean(com.cCurpTecnico);
                string claveCom = string.IsNullOrEmpty(com.cClaveComunidad) ? "Sin_Clave_" + com.iCveComunidad : clean(com.cClaveComunidad);

                try
                {
                    var docsComunidad = await _documentosRepo.ListarDocumentosComunidad(com.iCveComunidad);
                    if (docsComunidad != null)
                    {
                        var docTasks = docsComunidad.Select(async doc =>
                        {
                            if (string.IsNullOrEmpty(doc.cGoogleDriveFileId)) return;
                            await semaphore.WaitAsync();
                            try
                            {
                                using var stream = await _googleDriveService.DescargarArchivo(doc.cGoogleDriveFileId);
                                using var ms = new MemoryStream();
                                await stream.CopyToAsync(ms);
                                string path = $"{entidad}/{curpTecnico}/{claveCom}/DOCUMENTACION CM/{clean(doc.cNombreOriginalArchivo ?? $"doc_{doc.iCveComunidadDocumento}.pdf")}";
                                downloadItems.Add((path, ms.ToArray()));
                            }
                            catch { }
                            finally
                            {
                                semaphore.Release();
                            }
                        });
                        await Task.WhenAll(docTasks);
                    }
                }
                catch { }
            });

            await Task.WhenAll(comTasks);

            // 2. Descarga paralela de documentos de productores
            var prodTasks = producersList.Select(async prod =>
            {
                var com = communitiesList.Find(c => c.iCveComunidad == prod.iCveComunidad);
                string entidad = !string.IsNullOrEmpty(prod.cEntidad) ? clean(prod.cEntidad) : (com != null && !string.IsNullOrEmpty(com.cEntidad) ? clean(com.cEntidad) : "Sin Entidad");
                string curpTecnico = com != null && !string.IsNullOrEmpty(com.cCurpTecnico) ? clean(com.cCurpTecnico) : "Sin Tecnico";
                string claveCom = com != null && !string.IsNullOrEmpty(com.cClaveComunidad) ? clean(com.cClaveComunidad) : (com != null ? "Sin_Clave_" + com.iCveComunidad : $"Comunidad_{prod.iCveProductor}");
                string curpProd = string.IsNullOrEmpty(prod.cCURP) ? $"Productor_{prod.iCveProductor}" : clean(prod.cCURP);

                try
                {
                    var docsProductor = await _documentosRepo.ListarDocumentosProductor(prod.iCveProductor);
                    if (docsProductor != null)
                    {
                        var docTasks = docsProductor.Select(async doc =>
                        {
                            if (string.IsNullOrEmpty(doc.cGoogleDriveFileId)) return;
                            await semaphore.WaitAsync();
                            try
                            {
                                using var stream = await _googleDriveService.DescargarArchivo(doc.cGoogleDriveFileId);
                                using var ms = new MemoryStream();
                                await stream.CopyToAsync(ms);
                                string path = $"{entidad}/{curpTecnico}/{claveCom}/PRODUCTORES/{curpProd}/{clean(doc.cNombreOriginalArchivo ?? $"doc_{doc.iCveProductorDocumento}.pdf")}";
                                downloadItems.Add((path, ms.ToArray()));
                            }
                            catch { }
                            finally
                            {
                                semaphore.Release();
                            }
                        });
                        await Task.WhenAll(docTasks);
                    }
                }
                catch { }
            });

            await Task.WhenAll(prodTasks);

            // 3. Compresión rápida en memoria
            using var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var item in downloadItems)
                {
                    try
                    {
                        var entry = archive.CreateEntry(item.EntryPath, CompressionLevel.Fastest);
                        using var entryStream = entry.Open();
                        await entryStream.WriteAsync(item.Bytes, 0, item.Bytes.Length);
                    }
                    catch { }
                }
            }

            zipStream.Position = 0;
            return zipStream.ToArray();
        }

        public async Task<bool> ValidarDocumentoProductor(ValidarDocumentoDTO model, int idUsuario)
        {
            return await _documentosRepo.ValidarDocumentoProductor(
                model.IdDocumento, model.BValidado, idUsuario, model.Observaciones, model.cTipoValidacion);
        }

        public async Task<bool> ValidarDocumentoComunidad(ValidarDocumentoDTO model, int idUsuario)
        {
            return await _documentosRepo.ValidarDocumentoComunidad(
                model.IdDocumento, model.BValidado, idUsuario, model.Observaciones, model.cTipoValidacion);
        }

        public async Task<List<ConfiguracionDriveDTO>> ListarConfiguracionesDrive()
        {
            return await _documentosRepo.ListarConfiguracionesDrive();
        }

        public async Task<bool> ActivarNuevaConfiguracionDrive(NuevaConfiguracionDriveDTO model)
        {
            return await _documentosRepo.ActivarNuevaConfiguracionDrive(model);
        }

        public async Task<int> UpsertConfiguracionDrive(ConfiguracionDriveDTO model)
        {
            return await _documentosRepo.UpsertConfiguracionDrive(model);
        }

        public async Task<bool> MarcarComunidadCompleto(int iCveComunidad, bool bCompleto)
        {
            return await _documentosRepo.MarcarComunidadCompleto(iCveComunidad, bCompleto);
        }

        public async Task<REDABI_SembrandoVida_CartaFirmadaRespuestaDTO> ObtenerCartaSembrandoVida(int iCveProductor)
        {
            return await _documentosRepo.ObtenerCartaSembrandoVida(iCveProductor);
        }

        public async Task<bool> SubirCartaSembrandoVida(IFormFile file, int iCveProductor, int iCveUsuario)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("El archivo es inválido o está vacío.");

            var resValidacion = _pdfValidationService.ValidarCartaSembrandoVida(file);
            if (!resValidacion.EsValido)
                throw new InvalidOperationException(resValidacion.Mensaje);

            var productor = await _productorRepository.ObtenerPorId(iCveProductor);
            if (productor == null)
                throw new KeyNotFoundException("Productor no encontrado.");

            using var compressedStream = await _fileCompressorService.CompressFileAsync(file);

            string curp = productor.cCURP ?? productor.iCveProductor.ToString();
            string newFileName = $"{curp}_SV_Carta.pdf";

            var (folderIdProductor, _) = await _documentosRepo.ObtenerCarpetasDriveActivas();
            string fileId = await _googleDriveService.SubirArchivoStream(compressedStream, folderIdProductor, newFileName, "application/pdf");

            await _documentosRepo.GuardarCartaSembrandoVida(iCveProductor, fileId, file.FileName, iCveUsuario);
            return true;
        }

        public async Task<bool> EliminarCartaSembrandoVida(int iCveCartaFirmada, int iCveUsuario)
        {
            return await _documentosRepo.EliminarCartaSembrandoVida(iCveCartaFirmada, iCveUsuario);
        }

        private static readonly Dictionary<int, string> EtiquetasSuspension = new Dictionary<int, string>
        {
            { 1, "Cedula" }, { 2, "Resolucion" }, { 3, "Citatorio" }, { 4, "Instructivo" }
        };

        private static string ContentTypeSuspension(string? nombreArchivo)
        {
            return Path.GetExtension(nombreArchivo ?? "").ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        internal static string RecortarNombreArchivo(string nombre, int maximo = 200)
        {
            nombre = Path.GetFileName(nombre ?? "");
            if (nombre.Length <= maximo) return nombre;

            string extension = Path.GetExtension(nombre);
            if (extension.Length >= maximo) return nombre.Substring(0, maximo);
            return nombre.Substring(0, maximo - extension.Length) + extension;
        }

        public async Task<List<REDABI_SembrandoVida_DocumentoSuspensionDTO>> ListarSuspensionSembrandoVida(int iCveComunidad)
        {
            return await _documentosRepo.ListarSuspensionSembrandoVida(iCveComunidad);
        }

        public async Task<REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO> ObtenerSuspensionSembrandoVida(int iCveDocumentoSuspension)
        {
            return await _documentosRepo.ObtenerSuspensionSembrandoVida(iCveDocumentoSuspension)
                ?? throw new KeyNotFoundException("El documento de suspensión no existe o ya fue eliminado.");
        }

        public async Task<bool> SubirSuspensionSembrandoVida(IFormFile file, int iCveProductor, int iTipoDocumento, int iCveUsuario)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("El archivo es inválido o está vacío.");

            var resValidacion = _pdfValidationService.ValidarFormatoSuspensionSembrandoVida(file, iTipoDocumento);
            if (!resValidacion.EsValido)
                throw new InvalidOperationException(resValidacion.Mensaje);

            var productor = await _productorRepository.ObtenerPorId(iCveProductor)
                ?? throw new KeyNotFoundException("Productor no encontrado.");

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jpeg") extension = ".jpg";
            string contentType = ContentTypeSuspension(extension);

            // Las imágenes no se comprimen: reducirlas a 1080 px deja ilegible un documento fotografiado en vertical.
            Stream contenido = extension == ".pdf"
                ? await _fileCompressorService.CompressFileAsync(file)
                : file.OpenReadStream();

            string fileId;
            using (contenido)
            {
                string curp = productor.cCURP ?? productor.iCveProductor.ToString();
                string newFileName = $"{curp}_SV_{EtiquetasSuspension[iTipoDocumento]}{extension}";

                var (folderIdProductor, _) = await _documentosRepo.ObtenerCarpetasDriveActivas();
                fileId = await _googleDriveService.SubirArchivoStream(contenido, folderIdProductor, newFileName, contentType);
            }

            try
            {
                await _documentosRepo.GuardarSuspensionSembrandoVida(iCveProductor, iTipoDocumento, fileId, RecortarNombreArchivo(file.FileName), iCveUsuario);
            }
            catch
            {
                try { await _googleDriveService.EliminarArchivo(fileId); } catch { }
                throw;
            }
            return true;
        }

        public async Task<bool> EliminarSuspensionSembrandoVida(int iCveDocumentoSuspension, int iCveUsuario)
        {
            return await _documentosRepo.EliminarSuspensionSembrandoVida(iCveDocumentoSuspension, iCveUsuario);
        }

        public async Task<(Stream Contenido, string ContentType, string NombreDescarga)> DescargarSuspensionSembrandoVida(REDABI_SembrandoVida_DocumentoSuspensionArchivoDTO documento)
        {
            if (string.IsNullOrWhiteSpace(documento.cFileId))
                throw new KeyNotFoundException("El documento de suspensión no tiene archivo asociado.");

            var productor = await _productorRepository.ObtenerPorId(documento.iCveProductor);
            string curp = productor?.cCURP ?? documento.iCveProductor.ToString();
            string extension = Path.GetExtension(documento.cNombreArchivo ?? "").ToLowerInvariant();
            if (extension == ".jpeg") extension = ".jpg";
            string etiqueta = EtiquetasSuspension.GetValueOrDefault(documento.iTipoDocumento, "Documento");

            var stream = await _googleDriveService.DescargarArchivo(documento.cFileId);
            return (stream, ContentTypeSuspension(documento.cNombreArchivo), $"{curp}_SV_{etiqueta}{extension}");
        }
    }
}
