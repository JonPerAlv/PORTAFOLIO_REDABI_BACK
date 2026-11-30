using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using REDABI.Model;

namespace REDABI.DAL.DBContext;

public partial class admin_REDABIContext : DbContext
{
    public admin_REDABIContext()
    {
    }

    public admin_REDABIContext(DbContextOptions<admin_REDABIContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CatEntidadFederativa> CatEntidadFederativas { get; set; }

    public virtual DbSet<CatMunicipio> CatMunicipios { get; set; }

    public virtual DbSet<Cat_PerfilAcademico> Cat_PerfilAcademicos { get; set; }

    public virtual DbSet<MIG_CatEstatusPage> MIG_CatEstatusPages { get; set; }

    public virtual DbSet<MIG_CatEstatusRol> MIG_CatEstatusRols { get; set; }

    public virtual DbSet<MIG_CatEstatusUsuario> MIG_CatEstatusUsuarios { get; set; }

    public virtual DbSet<MIG_CatHerramientum> MIG_CatHerramienta { get; set; }

    public virtual DbSet<MIG_CatPagina> MIG_CatPaginas { get; set; }

    public virtual DbSet<MIG_CatRol> MIG_CatRols { get; set; }

    public virtual DbSet<MIG_EstatusPage> MIG_EstatusPages { get; set; }

    public virtual DbSet<MIG_RolOperacion> MIG_RolOperacions { get; set; }

    public virtual DbSet<MIG_Usuario> MIG_Usuarios { get; set; }

    public virtual DbSet<MIG_UsuariosAcceso> MIG_UsuariosAccesos { get; set; }

    public virtual DbSet<MIG_UsuariosDetalle> MIG_UsuariosDetalles { get; set; }

    public virtual DbSet<REDABI_BitacoraAcceso> REDABI_BitacoraAccesos { get; set; }

    public virtual DbSet<REDABI_BitacoraMunicipio> REDABI_BitacoraMunicipios { get; set; }

    public virtual DbSet<REDABI_CatCargoTecnico> REDABI_CatCargoTecnicos { get; set; }

    public virtual DbSet<REDABI_CatCategoriaCultivo> REDABI_CatCategoriaCultivos { get; set; }

    public virtual DbSet<REDABI_CatCicloProductivo> REDABI_CatCicloProductivos { get; set; }

    public virtual DbSet<REDABI_CatCultivoSistema> REDABI_CatCultivoSistemas { get; set; }

    public virtual DbSet<REDABI_CatEstatusAcademico> REDABI_CatEstatusAcademicos { get; set; }

    public virtual DbSet<REDABI_CatEstatusOperacion> REDABI_CatEstatusOperacions { get; set; }

    public virtual DbSet<REDABI_CatGradoAcademico> REDABI_CatGradoAcademicos { get; set; }

    public virtual DbSet<REDABI_CatGrupoIndigena> REDABI_CatGrupoIndigenas { get; set; }

    public virtual DbSet<REDABI_CatLenguaIndigena> REDABI_CatLenguaIndigenas { get; set; }

    public virtual DbSet<REDABI_CatPuesto> REDABI_CatPuestos { get; set; }

    public virtual DbSet<REDABI_CatPosesion> REDABI_CatPosesions { get; set; }
    public virtual DbSet<REDABI_CatInstrumentoAcreditaPosesion> REDABI_CatInstrumentoAcreditaPosesions { get; set; }
    public virtual DbSet<REDABI_CatEstadoTerreno> REDABI_CatEstadoTerrenos { get; set; }
    public virtual DbSet<REDABI_CatTipoCultivo> REDABI_CatTipoCultivos { get; set; }
    public virtual DbSet<REDABI_CatCultivoPredominante> REDABI_CatCultivoPredominantes { get; set; }

    public virtual DbSet<REDABI_CatTopoforma> REDABI_CatTopoformas { get; set; }

    public virtual DbSet<REDABI_CatTipoSuelo> REDABI_CatTipoSuelos { get; set; }

    public virtual DbSet<REDABI_CatHabitoCrecimiento> REDABI_CatHabitoCrecimientos { get; set; }

    public virtual DbSet<REDABI_Programa> REDABI_Programas { get; set; }

    public virtual DbSet<REDABI_ProductorPrograma> REDABI_ProductorProgramas { get; set; }

    public virtual DbSet<REDABI_CatRegimenAgrario> REDABI_CatRegimenAgrarios { get; set; }

    public virtual DbSet<REDABI_CatRegimenHidrico> REDABI_CatRegimenHidricos { get; set; }

    public virtual DbSet<REDABI_CatReporte> REDABI_CatReportes { get; set; }

    public virtual DbSet<REDABI_CatSexo> REDABI_CatSexos { get; set; }

    public virtual DbSet<REDABI_CatUniversidad> REDABI_CatUniversidads { get; set; }

    public virtual DbSet<REDABI_ComunidadesMilpera> REDABI_ComunidadesMilperas { get; set; }

    public virtual DbSet<REDABI_Config2FA> REDABI_Config2FAs { get; set; }

    public virtual DbSet<REDABI_HistorialMigracionProductor> REDABI_HistorialMigracionProductors { get; set; }

    public virtual DbSet<REDABI_HistorialMigracione> REDABI_HistorialMigraciones { get; set; }

    public virtual DbSet<REDABI_IntentosFallido> REDABI_IntentosFallidos { get; set; }

    public virtual DbSet<REDABI_ModulosInnovacion> REDABI_ModulosInnovacions { get; set; }

    public virtual DbSet<REDABI_Parcela> REDABI_Parcelas { get; set; }

    public virtual DbSet<REDABI_Parcelas_CultivosAsociado> REDABI_Parcelas_CultivosAsociados { get; set; }

    public virtual DbSet<REDABI_Parcelas_Variedade> REDABI_Parcelas_Variedades { get; set; }

    public virtual DbSet<REDABI_Parcelas_RazasMaiz> REDABI_Parcelas_RazasMaizs { get; set; }

    public virtual DbSet<REDABI_CatRazaMaiz> REDABI_CatRazaMaizs { get; set; }

    public virtual DbSet<REDABI_PeriodosCaptura> REDABI_PeriodosCapturas { get; set; }

    public virtual DbSet<REDABI_Productore> REDABI_Productores { get; set; }

    public virtual DbSet<REDABI_Tecnico> REDABI_Tecnicos { get; set; }

    public virtual DbSet<REDABI_Tecnico_UbicacionesAdicionale> REDABI_Tecnico_UbicacionesAdicionales { get; set; }

    public virtual DbSet<REDABI_Tecnico_Verificacion> REDABI_Tecnico_Verificacions { get; set; }

    public virtual DbSet<REDABI_TokensVerificacion> REDABI_TokensVerificacions { get; set; }

    public virtual DbSet<V_DatosTecnico> V_DatosTecnicos { get; set; }

    public virtual DbSet<V_MIG_RolPaginaPermiso> V_MIG_RolPaginaPermisos { get; set; }

    public virtual DbSet<V_UsuarioRolDetalle> V_UsuarioRolDetalles { get; set; }

    // DbSets para Stored Procedures de Dashboard (usar modelos keyless en lugar de DTOs)
    public virtual DbSet<REDABI_DashboardConteos> REDABI_DashboardConteos { get; set; }
    public virtual DbSet<REDABI_DashboardGeneral> REDABI_DashboardGeneral { get; set; }
    public virtual DbSet<REDABI_DashboardDetalle> REDABI_DashboardDetalle { get; set; }
    public virtual DbSet<REDABI_DashboardDetalleTecnicos> REDABI_DashboardDetalleTecnicos { get; set; }

    // Alias de compatibilidad para código existente (singular)
    public virtual DbSet<REDABI_Productore> REDABI_Productor => REDABI_Productores;
    public virtual DbSet<REDABI_PeriodosCaptura> REDABI_PeriodosCaptura => REDABI_PeriodosCapturas;
    public virtual DbSet<REDABI_HistorialMigracionProductor> REDABI_HistorialMigracionProductor => REDABI_HistorialMigracionProductors;
    public virtual DbSet<CatEntidadFederativa> CatEntidadFederativa => CatEntidadFederativas;
    public virtual DbSet<CatMunicipio> CatMunicipio => CatMunicipios;
    public virtual DbSet<Cat_PerfilAcademico> Cat_PerfilAcademico => Cat_PerfilAcademicos;
    public virtual DbSet<MIG_CatEstatusPage> MIG_CatEstatusPage => MIG_CatEstatusPages;
    public virtual DbSet<MIG_CatEstatusRol> MIG_CatEstatusRol => MIG_CatEstatusRols;
    public virtual DbSet<MIG_CatPagina> MIG_CatPagina => MIG_CatPaginas;
    public virtual DbSet<MIG_CatRol> MIG_CatRol => MIG_CatRols;
    public virtual DbSet<MIG_EstatusPage> MIG_EstatusPage => MIG_EstatusPages;
    public virtual DbSet<MIG_RolOperacion> MIG_RolOperacion => MIG_RolOperacions;
    public virtual DbSet<MIG_UsuariosAcceso> MIG_UsuariosAcceso => MIG_UsuariosAccesos;
    public virtual DbSet<MIG_UsuariosDetalle> MIG_UsuariosDetalle => MIG_UsuariosDetalles;
    public virtual DbSet<REDABI_CatCargoTecnico> REDABI_CatCargoTecnico => REDABI_CatCargoTecnicos;
    public virtual DbSet<REDABI_CatCategoriaCultivo> REDABI_CatCategoriaCultivo => REDABI_CatCategoriaCultivos;
    public virtual DbSet<REDABI_CatCicloProductivo> REDABI_CatCicloProductivo => REDABI_CatCicloProductivos;
    public virtual DbSet<REDABI_CatCultivoSistema> REDABI_CatCultivoSistema => REDABI_CatCultivoSistemas;
    public virtual DbSet<REDABI_CatEstatusAcademico> REDABI_CatEstatusAcademico => REDABI_CatEstatusAcademicos;
    public virtual DbSet<REDABI_CatEstatusOperacion> REDABI_CatEstatusOperacion => REDABI_CatEstatusOperacions;
    public virtual DbSet<REDABI_CatGradoAcademico> REDABI_CatGradoAcademico => REDABI_CatGradoAcademicos;
    public virtual DbSet<REDABI_CatGrupoIndigena> REDABI_CatGrupoIndigena => REDABI_CatGrupoIndigenas;
    public virtual DbSet<REDABI_CatLenguaIndigena> REDABI_CatLenguaIndigena => REDABI_CatLenguaIndigenas;
    public virtual DbSet<REDABI_CatPuesto> REDABI_CatPuesto => REDABI_CatPuestos;
    public virtual DbSet<REDABI_CatRegimenAgrario> REDABI_CatRegimenAgrario => REDABI_CatRegimenAgrarios;
    public virtual DbSet<REDABI_CatRegimenHidrico> REDABI_CatRegimenHidrico => REDABI_CatRegimenHidricos;
    public virtual DbSet<REDABI_CatReporte> REDABI_CatReporte => REDABI_CatReportes;
    public virtual DbSet<REDABI_CatSexo> REDABI_CatSexo => REDABI_CatSexos;
    public virtual DbSet<REDABI_CatUniversidad> REDABI_CatUniversidad => REDABI_CatUniversidads;
    public virtual DbSet<REDABI_CatRazaMaiz> REDABI_CatRazaMaiz => REDABI_CatRazaMaizs;
    public virtual DbSet<REDABI_Config2FA> REDABI_Config2FA => REDABI_Config2FAs;
    public virtual DbSet<REDABI_ModulosInnovacion> REDABI_ModulosInnovacion => REDABI_ModulosInnovacions;
    public virtual DbSet<REDABI_Tecnico> REDABI_Tecnico => REDABI_Tecnicos;
    public virtual DbSet<REDABI_Tecnico_Verificacion> REDABI_Tecnico_Verificacion => REDABI_Tecnico_Verificacions;
    public virtual DbSet<REDABI_TokensVerificacion> REDABI_TokensVerificacion => REDABI_TokensVerificacions;
    public virtual DbSet<V_DatosTecnico> V_DatosTecnico => V_DatosTecnicos;
    public virtual DbSet<V_UsuarioRolDetalle> V_UsuarioRolDetalle => V_UsuarioRolDetalles;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatEntidadFederativa>(entity =>
        {
            entity.Property(e => e.iCveEntidadFederativa).ValueGeneratedNever();
        });

        modelBuilder.Entity<CatMunicipio>(entity =>
        {
            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveMunicipio }, "IX_Municipio_Estado").HasFillFactor(95);

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.CatMunicipios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CatMunicipio_CatEntidadFederativa");
        });

        modelBuilder.Entity<MIG_CatEstatusPage>(entity =>
        {
            entity.HasKey(e => e.iCveCatEstatusPage).HasName("PK_CatEstatusPage");
        });

        modelBuilder.Entity<MIG_CatEstatusRol>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus).HasName("PK_CatEstatusRol");
        });

        modelBuilder.Entity<MIG_CatEstatusUsuario>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus).HasName("PK_CatEstatusUsuarios");

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
        });

        modelBuilder.Entity<MIG_CatHerramientum>(entity =>
        {
            entity.HasKey(e => e.iCveHerramienta).HasName("PK_MIG_Herramienta");

            entity.Property(e => e.iCveHerramienta).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<MIG_CatPagina>(entity =>
        {
            entity.HasKey(e => e.iCvePagina).HasName("PK_MIG_Pagina");

            entity.Property(e => e.iCvePagina).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveHerramientaNavigation).WithMany(p => p.MIG_CatPaginas).HasConstraintName("FK_MIG_Pagina_MIG_Herramienta");
        });

        modelBuilder.Entity<MIG_CatRol>(entity =>
        {
            entity.HasKey(e => e.iCveRol).HasName("PK_MIG_Rol");

            entity.Property(e => e.iCveRol).ValueGeneratedNever();
            entity.Property(e => e.dFechaultimaActualizacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.MIG_CatRols).HasConstraintName("FK_MIG_Rol_CatEstatusRol");
        });

        modelBuilder.Entity<MIG_EstatusPage>(entity =>
        {
            entity.HasOne(d => d.iCveCatEstatusPageNavigation).WithMany(p => p.MIG_EstatusPages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_EstatusPage_MIG_CatEstatusPage");
        });

        modelBuilder.Entity<MIG_RolOperacion>(entity =>
        {
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.dFechaUltimaActualizacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCvePaginaNavigation).WithMany(p => p.MIG_RolOperacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Pagina");

            entity.HasOne(d => d.iCveRolNavigation).WithMany(p => p.MIG_RolOperacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Rol");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.MIG_RolOperacioniCveUsuarioRegistroNavigations).HasConstraintName("FK_MIG_RolOperacion_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.MIG_RolOperacioniCveUsuarioUltimaActualizacionNavigations).HasConstraintName("FK_MIG_RolOperacion_MIG_Usuarios1");
        });

        modelBuilder.Entity<MIG_Usuario>(entity =>
        {
            entity.HasKey(e => e.iCveUsuario).HasName("PK_MIG_Usuarios_1");

            entity.Property(e => e.dFechaUltimaActualizacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.MIG_Usuarios).HasConstraintName("FK_MIG_Usuarios_CatEntidadFederativa");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.MIG_Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_Usuarios_CatEstatusUsuarios");

            entity.HasOne(d => d.iCveRolNavigation).WithMany(p => p.MIG_Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_Usuarios_MIG_Rol");
        });

        modelBuilder.Entity<MIG_UsuariosAcceso>(entity =>
        {
            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany(p => p.MIG_UsuariosAccesos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_UsuariosAcceso_MIG_Usuarios");
        });

        modelBuilder.Entity<MIG_UsuariosDetalle>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_MIG_UsuarioDetalle");

            entity.Property(e => e.cCURP).IsFixedLength();

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.MIG_UsuariosDetalles).HasConstraintName("FK_MIG_UsuariosDetalle_CatEntidadFederativa");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioNavigations).HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioRegistroNavigations).HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios1");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioUltimaActualizacionNavigations).HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios2");
        });

        // Marca las entidades de dashboard como sin clave (keyless) ya que se usan para proyecciones/SP
        modelBuilder.Entity<REDABI_DashboardConteos>().HasNoKey();
        modelBuilder.Entity<REDABI_DashboardGeneral>().HasNoKey();
        modelBuilder.Entity<REDABI_DashboardDetalle>().HasNoKey();
        modelBuilder.Entity<REDABI_DashboardDetalleTecnicos>().HasNoKey();

        modelBuilder.Entity<REDABI_BitacoraAcceso>(entity =>
        {
            entity.HasKey(e => e.iCveBitacoraAcceso).HasName("PK__REDABI_B__07549E876F1BD31C");

            entity.Property(e => e.bExitoso).HasDefaultValueSql("((0))");
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<REDABI_BitacoraMunicipio>(entity =>
        {
            entity.HasKey(e => e.iCveBitacoraMunicipio).HasName("PK__REDABI_B__2D025727FE86E1C4");

            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<REDABI_CatCargoTecnico>(entity =>
        {
            entity.HasKey(e => e.iCveCargoTecnico).HasName("PK_PRONAT_CatTecnicoCargo");
        });

        modelBuilder.Entity<REDABI_CatCategoriaCultivo>(entity =>
        {
            entity.HasKey(e => e.iCveCategoriaCultivo).HasName("PK_PRONAT_CatCategoriaCultivo");
        });

        modelBuilder.Entity<REDABI_CatCicloProductivo>(entity =>
        {
            entity.HasKey(e => e.iCveCicloProductivo).HasName("PK_PRONAT_CatCicloProductivo");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatCultivoSistema>(entity =>
        {
            entity.HasKey(e => e.iCveCultivoSistema).HasName("PK_PRONAT_CatCultivoSistema_1");
        });

        modelBuilder.Entity<REDABI_CatEstatusAcademico>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusAcademico).HasName("PK__REDABI_C__615468130C839B13");

            entity.Property(e => e.iCveEstatusAcademico).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.bEstatus).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatEstatusOperacion>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusOperacion).HasName("PK_PRONAT_CatEstatusOperacion");
        });

        modelBuilder.Entity<REDABI_CatGradoAcademico>(entity =>
        {
            entity.HasKey(e => e.iCveGradoAcademico).HasName("PK__REDABI_C__31D26CD6043CA7BE");

            entity.Property(e => e.iCveGradoAcademico).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.bEstatus).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatGrupoIndigena>(entity =>
        {
            entity.HasKey(e => e.iCveGrupoIndigena).HasName("PK_PRONAT_CatGrupoIndigena");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatLenguaIndigena>(entity =>
        {
            entity.HasKey(e => e.iCveLenguaIndigena).HasName("PK_PRONAT_CatLenguaIndigena");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatPuesto>(entity =>
        {
            entity.HasKey(e => e.iCvePuesto).HasName("PK__REDABI_C__269EE1C5E638ECF1");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatRegimenAgrario>(entity =>
        {
            entity.HasKey(e => e.iCveRegimenAgrario).HasName("PK_PRONAT_CatRegimenAgrario");
        });

        modelBuilder.Entity<REDABI_CatRegimenHidrico>(entity =>
        {
            entity.HasKey(e => e.iCveRegimenHidrico).HasName("PK__PRONAT_C__4D3FB4549404AAFF");
        });

        modelBuilder.Entity<REDABI_CatReporte>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatSexo>(entity =>
        {
            entity.HasKey(e => e.iCveSexo).HasName("PK__REDABI_C__5813E51DED07510A");

            entity.Property(e => e.iCveSexo).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_CatUniversidad>(entity =>
        {
            entity.HasKey(e => e.iCveUniversidad).HasName("PK__REDABI_C__5D6F00DEB7E065D6");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_CatUniversidads)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REDABI_CatUniversidad_CatEntidadFederativa");
        });

        modelBuilder.Entity<REDABI_ComunidadesMilpera>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_ComunidadesMilperas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComunidadesMilperas_Entidad");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.REDABI_ComunidadesMilperas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComunidadesMilperas_Tecnico");

            entity.HasOne(d => d.iCve).WithMany(p => p.REDABI_ComunidadesMilperas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ComunidadesMilperas_Municipio");
        });

        modelBuilder.Entity<REDABI_Config2FA>(entity =>
        {
            entity.HasKey(e => e.iCveConfig2FA).HasName("PK__REDABI_C__ADAB4C81D07B7BA8");

            entity.Property(e => e.bHabilitado).HasDefaultValueSql("((0))");
            entity.Property(e => e.bVerificado).HasDefaultValueSql("((0))");
            entity.Property(e => e.iIntentosVerificacion).HasDefaultValueSql("((0))");
        });

        modelBuilder.Entity<REDABI_HistorialMigracionProductor>(entity =>
        {
            entity.HasKey(e => e.iCveHistorial).HasName("PK__REDABI_H__CFD33C61A5B34BD7");

            entity.Property(e => e.dFechaCambio).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveTecnicoAnteriorNavigation).WithMany(p => p.REDABI_HistorialMigracionProductoriCveTecnicoAnteriorNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_TecnicoAnt");

            entity.HasOne(d => d.iCveTecnicoNuevoNavigation).WithMany(p => p.REDABI_HistorialMigracionProductoriCveTecnicoNuevoNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_TecnicoNvo");

            entity.HasOne(d => d.iCveUsuarioCambioNavigation).WithMany(p => p.REDABI_HistorialMigracionProductors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_Usuario");
        });

        modelBuilder.Entity<REDABI_HistorialMigracione>(entity =>
        {
            entity.Property(e => e.dFechaMigracion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany(p => p.REDABI_HistorialMigraciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialMigraciones_Usuario");
        });

        modelBuilder.Entity<REDABI_IntentosFallido>(entity =>
        {
            entity.HasKey(e => e.iCveIntentoFallido).HasName("PK__REDABI_I__1210EC43EC1A8B13");

            entity.Property(e => e.bBloqueado).HasDefaultValueSql("((0))");
            entity.Property(e => e.dFechaPrimerIntento).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.dFechaUltimoIntento).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.iCantidadIntentos).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_ModulosInnovacion>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveComunidadNavigation).WithMany(p => p.REDABI_ModulosInnovacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ModulosInnovacion_Comunidad");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_ModulosInnovacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ModulosInnovacion_Entidad");

            entity.HasOne(d => d.iCveRegimenHidricoNavigation).WithMany(p => p.REDABI_ModulosInnovacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ModulosInnovacion_Regimen");

            entity.HasOne(d => d.iCve).WithMany(p => p.REDABI_ModulosInnovacions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ModulosInnovacion_Municipio");
        });

        modelBuilder.Entity<REDABI_Parcela>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cClaveGeo).IsFixedLength();
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_Parcelas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_Entidad");

            entity.HasOne(d => d.iCveProductorNavigation).WithMany(p => p.REDABI_Parcelas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_Productor");

            entity.HasOne(d => d.iCveComunidadNavigation).WithMany()
                .HasForeignKey(d => d.iCveComunidad)
                .HasConstraintName("FK_REDABI_Parcelas_REDABI_ComunidadesMilperas");

            entity.HasOne(d => d.iCveRegimenHidricoNavigation).WithMany(p => p.REDABI_Parcelas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_Regimen");

            entity.HasOne(d => d.iCve).WithMany(p => p.REDABI_Parcelas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_Municipio");
        });

        modelBuilder.Entity<REDABI_Parcelas_CultivosAsociado>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveParcelaNavigation).WithMany(p => p.REDABI_Parcelas_CultivosAsociados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_CultivosAsociados_Parcela");
        });

        modelBuilder.Entity<REDABI_Parcelas_Variedade>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveParcelaNavigation).WithMany(p => p.REDABI_Parcelas_Variedades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_Variedades_Parcela");
        });

        modelBuilder.Entity<REDABI_CatRazaMaiz>(entity =>
        {
            entity.HasKey(e => e.iCveRazaMaiz).HasName("PK_REDABI_CatRazaMaiz");
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<REDABI_Parcelas_RazasMaiz>(entity =>
        {
            entity.HasKey(e => e.iCveParcelaRazaMaiz).HasName("PK_REDABI_Parcelas_RazasMaiz");

            entity.HasOne(d => d.iCveParcelaNavigation).WithMany(p => p.REDABI_Parcelas_RazasMaizs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Parcelas_RazasMaiz_Parcela");

            entity.HasOne(d => d.iCveRazaMaizNavigation).WithMany(p => p.REDABI_Parcelas_RazasMaiz)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parcelas_RazasMaiz_RazaMaiz");
        });

        modelBuilder.Entity<REDABI_PeriodosCaptura>(entity =>
        {
            entity.HasKey(e => e.iCvePeriodo).HasName("PK__REDABI_P__B8C84C512A17B141");

            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<REDABI_Productore>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cCURP).IsFixedLength();
            entity.Property(e => e.cClaveGeo).IsFixedLength();
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.iCveComunidadNavigation).WithMany(p => p.REDABI_Productores)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productores_Comunidad");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_Productores)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productores_Entidad");

            entity.HasOne(d => d.iCveLenguaIndigenaNavigation).WithMany(p => p.REDABI_Productores).HasConstraintName("FK_Productores_Lengua");

            entity.HasOne(d => d.iCvePuebloIndigenaNavigation).WithMany(p => p.REDABI_Productores).HasConstraintName("FK_Productores_Pueblo");

            entity.HasOne(d => d.iCve).WithMany(p => p.REDABI_Productores)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productores_Municipio");
        });

        modelBuilder.Entity<REDABI_Tecnico>(entity =>
        {
            entity.HasKey(e => e.iCveTecnico).HasName("PK_PRONAT_Tecnico");

            entity.HasIndex(e => new { e.iCveEstatusOperacion, e.iCveTecnico }, "IX_Tecnico_Activos").HasFillFactor(90);

            entity.Property(e => e.bValidado).HasDefaultValueSql("((0))");
            entity.Property(e => e.cCURP).IsFixedLength();

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.REDABI_Tecnicos).HasConstraintName("FK_REDABI_Tecnico_CatEntidadFederativa");

            entity.HasOne(d => d.iCvePerfilAcademicoNavigation).WithMany(p => p.REDABI_Tecnicos).HasConstraintName("FK_REDABI_Tecnico_Cat_PerfilAcademico");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.REDABI_TecnicoiCveUsuarioRegistroNavigations).HasConstraintName("FK_REDABI_Tecnico_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.REDABI_TecnicoiCveUsuarioUltimaActualizacionNavigations).HasConstraintName("FK_REDABI_Tecnico_MIG_Usuarios1");

            entity.HasOne(d => d.iCve).WithMany(p => p.REDABI_Tecnicos).HasConstraintName("FK_REDABI_Tecnico_CatMunicipio");
        });

        modelBuilder.Entity<REDABI_Tecnico_UbicacionesAdicionale>(entity =>
        {
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<REDABI_Tecnico_Verificacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_PRONAT_Tecnico_Verificacion");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.REDABI_Tecnico_Verificacions).HasConstraintName("FK_REDABI_Tecnico_Verificacion_MIG_Usuarios");
        });

        modelBuilder.Entity<REDABI_TokensVerificacion>(entity =>
        {
            entity.HasKey(e => e.iCveTokenVerificacion).HasName("PK__REDABI_T__945F1E5456260AB4");

            entity.Property(e => e.bUsado).HasDefaultValueSql("((0))");
        });

        modelBuilder.Entity<V_DatosTecnico>(entity =>
        {
            entity.ToView("V_DatosTecnico");

            entity.Property(e => e.cCURP).IsFixedLength();
        });

        modelBuilder.Entity<V_MIG_RolPaginaPermiso>(entity =>
        {
            entity.ToView("V_MIG_RolPaginaPermisos");
        });

        modelBuilder.Entity<V_UsuarioRolDetalle>(entity =>
        {
            entity.ToView("V_UsuarioRolDetalle");
        });

        modelBuilder.Entity<REDABI_ProductorPrograma>(entity =>
        {
            entity.HasKey(e => new { e.iCveProductor, e.iCvePrograma });
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
