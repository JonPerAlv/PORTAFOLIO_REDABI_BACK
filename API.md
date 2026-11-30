# Contrato API — Indicadores Maíz (`api/IndicadoresMaiz`)

Documentación de contrato correspondiente a `JonPerAlv/REDABI_BACK#136` y `#138`.
Todos los endpoints requieren autenticación Bearer JWT (`[Authorize]`), usan `BaseApiController.HandleAsync` y resuelven la identidad desde el token (`ObtenerIdUsuarioLogueado()`). No se usan `enum` en los DTOs.

## Endpoints

| Método | Ruta | Body / Query | Respuesta |
| :--- | :--- | :--- | :--- |
| `GET` | `api/IndicadoresMaiz/Catalogos` | `?bSoloActivos=true` (opcional) | `Response<IMCatalogosDTO>` |
| `GET` | `api/IndicadoresMaiz/Modulos` | `?iCveCiclo=` (opcional, por defecto ciclo vigente) | `Response<List<IMModuloDTO>>` |
| `GET` | `api/IndicadoresMaiz/Instrumento/{iCveParcela}` | `?iCveCiclo=` (opcional, por defecto ciclo vigente) | `Response<IMInstrumentoDTO>` |
| `PUT` | `api/IndicadoresMaiz/Guardar/{iCveInstrumento}` | `[FromBody] IMInstrumentoDTO` | `Response<bool>` |
| `PUT` | `api/IndicadoresMaiz/Finalizar/{iCveInstrumento}` | — | `Response<bool>` (`status: false` + faltantes en `msg`) |
| `PUT` | `api/IndicadoresMaiz/Reabrir/{iCveInstrumento}` | — | `Response<bool>` |
| `POST` | `api/IndicadoresMaiz/Foto/{iCveInstrumento}` | `[FromForm] IFormFile file` (JPEG/PNG/HEIC por firma de bytes, máx. 10 MB) | `Response<IMFotoDTO>` |
| `GET` | `api/IndicadoresMaiz/Foto/{iCveInstrumento}` | — | Archivo de imagen (`image/jpeg`, `image/png`, `image/heic`) |
