using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using REDABI.BLL.Servicios;
using REDABI.BLL.Servicios.Contrato;
using REDABI.DAL.DBContext;
using REDABI.DAL.Repositorios;
using REDABI.DAL.Repositorios.Contrato;
using Redabi.Curp;
using REDABI.Utility;
using REDABI.Utility.Logging;

namespace REDABI.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("cadenaSQL");
            ConnectionUtils.Initialize(connectionString);

            services.AddDbContext<admin_REDABIContext>(options =>
            {
                options.UseSqlServer(ConnectionUtils.GetConnStr());
            });

            services.AddCurpDocumentReader(configuration);
            services.AddIneDocumentReader(configuration);

            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddAutoMapper(typeof(AutoMapperProfile));

            services.AddScoped<IUsuariosRepository, UsuariosRepository>();
            services.AddScoped<IREDABI_Repository, REDABI_Repository>();
            services.AddScoped<IReportes_Repository, Reportes_Repository>();
            services.AddScoped<ICargaMasivaRepository, CargaMasivaRepository>();
            services.AddScoped<IComunidadesRepository, ComunidadesRepository>();
            services.AddScoped<IParcelasRepository, ParcelasRepository>();
            services.AddScoped<IModulosInnovacionRepository, ModulosInnovacionRepository>();
            services.AddScoped<IProductorRepository, ProductorRepository>();
            services.AddScoped<IDocumentosRepository, DocumentosRepository>();
            services.AddScoped<IJcfRepository, JcfRepository>();
            services.AddScoped<IAvisosRepository, AvisosRepository>();
            services.AddScoped<IRevisionRepository, RevisionRepository>();
            services.AddScoped<INotificacionesRepository, NotificacionesRepository>();
            services.AddScoped<IBitacoraRepository, BitacoraRepository>();
            services.AddScoped<ISeguimientoVegetativoRepository, SeguimientoVegetativoRepository>();
            services.AddScoped<IMaiztraRepository, MaiztraRepository>();
            services.AddScoped<IOficinasCentralesRepository, OficinasCentralesRepository>();
            services.AddScoped<IIndicadoresMaizRepository, IndicadoresMaizRepository>();

            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IBitacoraService, BitacoraService>();
            services.AddScoped<ISeguimientoVegetativoService, SeguimientoVegetativoService>();
            services.AddScoped<IDocumentosService, DocumentosService>();
            services.AddScoped<IAvisosService, AvisosService>();
            services.AddScoped<IRevisionService, RevisionService>();
            services.AddScoped<INotificacionesService, NotificacionesService>();
            services.AddScoped<ICatalogosService, CatalogosService>();
            services.AddScoped<ITecnicosService, TecnicosService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IUnidadesService, UnidadesService>();
            services.AddScoped<IMIGService, MIGService>();
            services.AddScoped<IProductorService, ProductorService>();
            services.AddScoped<IComunidadesService, ComunidadesService>();
            services.AddScoped<IParcelasService, ParcelasService>();
            services.AddScoped<IModulosInnovacionService, ModulosInnovacionService>();
            services.AddScoped<IFileCompressorService, FileCompressorService>();
            services.AddScoped<IGoogleDriveService, GoogleDriveService>();
            services.AddScoped<IPdfValidationService, PdfValidationService>();
            services.AddScoped<IReporteService, ReporteService>();
            services.AddScoped<ICargaMasivaService, CargaMasivaService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IJcfService, JcfService>();
            services.AddScoped<IMaiztraService, MaiztraService>();
            services.AddScoped<IOficinasCentralesService, OficinasCentralesService>();
            services.AddScoped<IIndicadoresMaizService, IndicadoresMaizService>();
            services.AddTransient<IEmailService, EmailService>();

            services.AddMvcCore(options =>
            {
                options.Filters.Add<ExceptionFilter>();
            })
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_0);
        }
    }
}

