using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Redabi.Curp.Contratos;
using Redabi.Curp.Extraccion;
using Redabi.Curp.Infraestructura;
using Redabi.Curp.Modelo;

namespace Redabi.Curp;

/// <summary>
/// Registro en el contenedor. Solo depende de las abstracciones estandar de
/// Microsoft.Extensions, no del contenedor concreto de REDABI ni de REDABI.IOC:
/// se puede llamar desde Program.cs sin tocar Dependencia.cs.
///
/// Todo esto es opcional. Las clases se construyen igual a mano, y el proyecto de
/// consola de la carpeta demo lo hace asi para demostrarlo.
/// </summary>
public static class RegistroServicios
{
    /// <summary>
    /// Lee la configuracion de la seccion "Curp" de appsettings.json.
    ///
    ///   builder.Services.AddCurpDocumentReader(builder.Configuration);
    /// </summary>
    public static IServiceCollection AddCurpDocumentReader(
        this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.Configure<CurpOpciones>(configuracion.GetSection(CurpOpciones.SeccionConfiguracion));
        return RegistrarImplementaciones(servicios);
    }

    /// <summary>Configuracion en codigo, para pruebas o para hospedajes sin appsettings.</summary>
    public static IServiceCollection AddCurpDocumentReader(
        this IServiceCollection servicios, Action<CurpOpciones> configurar)
    {
        servicios.Configure(configurar);
        return RegistrarImplementaciones(servicios);
    }

    /// <summary>
    /// Registra el lector del reverso de la credencial INE.
    ///
    ///   builder.Services.AddIneDocumentReader(builder.Configuration);
    ///
    /// Comparte toda la infraestructura con el lector de CURP, asi que se puede llamar con
    /// AddCurpDocumentReader o sin el: los registros de infraestructura son idempotentes
    /// (TryAdd) y el motor de OCR es el mismo singleton, porque el idioma y la lista blanca
    /// viajan en cada peticion y no en el motor.
    /// </summary>
    public static IServiceCollection AddIneDocumentReader(
        this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.Configure<IneOpciones>(configuracion.GetSection(IneOpciones.SeccionConfiguracion));
        RegistrarImplementaciones(servicios);

        servicios.TryAddSingleton<IIneDocumentReader, IneDocumentReader>();
        return servicios;
    }

    private static IServiceCollection RegistrarImplementaciones(IServiceCollection servicios)
    {
        // Todas sin estado mutable compartido, asi que Singleton es correcto y evita
        // reconstruirlas en cada peticion.
        servicios.TryAddSingleton<IPdfTextoNativo, PdfPigTextoNativo>();
        servicios.TryAddSingleton<IPdfRasterizador, PdfiumRasterizador>();
        servicios.TryAddSingleton<ILectorQr, ZXingCppLectorQr>();
        servicios.TryAddSingleton<IPreprocesadorImagen, SkiaPreprocesador>();

        // El motor de OCR necesita sus opciones en el constructor porque valida en el
        // arranque que exista la carpeta de tessdata: mejor fallar al levantar la
        // aplicacion que en la primera subida de un usuario.
        servicios.TryAddSingleton<IOcrEngine>(sp =>
        {
            var ocrOpciones = sp.GetRequiredService<IOptions<CurpOpciones>>().Value.Ocr;
            if (!Path.IsPathRooted(ocrOpciones.RutaTessdata))
            {
                ocrOpciones.RutaTessdata = Path.Combine(AppContext.BaseDirectory, ocrOpciones.RutaTessdata);
            }
            return new TesseractOcrEngine(ocrOpciones);
        });

        servicios.TryAddSingleton<ICurpDocumentReader, CurpDocumentReader>();

        // Punto de extension: la comparacion contra base de datos se registra desde fuera.
        //   servicios.AddSingleton<IVerificadorExterno, MiComparadorContraBd>();
        // Sin registros, CurpDocumentReader recibe una coleccion vacia y no hace nada extra.

        return servicios;
    }
}
