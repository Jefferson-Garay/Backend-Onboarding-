using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class OnboardingDbContext : DbContext
{
    public OnboardingDbContext()
    {
    }

    public OnboardingDbContext(DbContextOptions<OnboardingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actividades> Actividades { get; set; }

    public virtual DbSet<Cursos> Cursos { get; set; }

    public virtual DbSet<CursosAsignados> CursosAsignados { get; set; }

    public virtual DbSet<DashboardMetricas> DashboardMetricas { get; set; }

    public virtual DbSet<Documentos> Documentos { get; set; }

    public virtual DbSet<Interacciones> Interacciones { get; set; }

    public virtual DbSet<Notificaciones> Notificaciones { get; set; }

    public virtual DbSet<NotificacionesEnviadas> NotificacionesEnviadas { get; set; }

    public virtual DbSet<PreguntasFrecuentes> PreguntasFrecuentes { get; set; }

    public virtual DbSet<Recursos> Recursos { get; set; }

    public virtual DbSet<RespuestasChatbot> RespuestasChatbot { get; set; }

    public virtual DbSet<Roles> Roles { get; set; }

    public virtual DbSet<Supervisores> Supervisores { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JEFFFERSON;Database=OnboardingDB;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actividades>(entity =>
        {
            entity.HasKey(e => e.IdActividad).HasName("PK__Activida__327F9BEDC2D6FEFA");

            entity.Property(e => e.IdActividad).HasColumnName("idActividad");
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Prioridad).HasMaxLength(20);
            entity.Property(e => e.Tipo).HasMaxLength(20);
            entity.Property(e => e.Titulo).HasMaxLength(150);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Actividades)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__Actividad__idUsu__3B75D760");
        });

        modelBuilder.Entity<Cursos>(entity =>
        {
            entity.HasKey(e => e.IdCurso).HasName("PK__Cursos__8551ED05E401D3D7");

            entity.Property(e => e.IdCurso).HasColumnName("idCurso");
            entity.Property(e => e.Categoria).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Url).HasMaxLength(255);
        });

        modelBuilder.Entity<CursosAsignados>(entity =>
        {
            entity.HasKey(e => e.IdCursoAsignado).HasName("PK__CursosAs__311A268D736DA3A0");

            entity.Property(e => e.IdCursoAsignado).HasColumnName("idCursoAsignado");
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.FechaAsignacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdCurso).HasColumnName("idCurso");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");

            entity.HasOne(d => d.IdCursoNavigation).WithMany(p => p.CursosAsignados)
                .HasForeignKey(d => d.IdCurso)
                .HasConstraintName("FK__CursosAsi__idCur__5165187F");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.CursosAsignados)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__CursosAsi__idUsu__5070F446");
        });

        modelBuilder.Entity<DashboardMetricas>(entity =>
        {
            entity.HasKey(e => e.IdDashboardMetrica).HasName("PK__Dashboar__8E6B77D28FB15ABA");

            entity.Property(e => e.IdDashboardMetrica).HasColumnName("idDashboardMetrica");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Documentos>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("PK__Document__572A36FC244F1DC5");

            entity.Property(e => e.IdDocumento).HasColumnName("idDocumento");
            entity.Property(e => e.Categoria).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.FechaSubida)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Icono).HasMaxLength(100);
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.Titulo).HasMaxLength(150);
            entity.Property(e => e.Url).HasMaxLength(255);
        });

        modelBuilder.Entity<Interacciones>(entity =>
        {
            entity.HasKey(e => e.IdInteraccion).HasName("PK__Interacc__E973603DD0A9FB39");

            entity.Property(e => e.IdInteraccion).HasColumnName("idInteraccion");
            entity.Property(e => e.Contexto).HasMaxLength(255);
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FeedbackUsuario).HasMaxLength(255);
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.ModeloUsado).HasMaxLength(50);
            entity.Property(e => e.Rol).HasMaxLength(50);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Interacciones)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__Interacci__idUsu__300424B4");
        });

        modelBuilder.Entity<Notificaciones>(entity =>
        {
            entity.HasKey(e => e.IdNotificacion).HasName("PK__Notifica__AFE1D7E48ADBCC74");

            entity.Property(e => e.IdNotificacion).HasColumnName("idNotificacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdCreadoPor).HasColumnName("idCreadoPor");
            entity.Property(e => e.Tipo).HasMaxLength(30);
            entity.Property(e => e.Titulo).HasMaxLength(100);

            entity.HasOne(d => d.IdCreadoPorNavigation).WithMany(p => p.Notificaciones)
                .HasForeignKey(d => d.IdCreadoPor)
                .HasConstraintName("FK__Notificac__idCre__4316F928");
        });

        modelBuilder.Entity<NotificacionesEnviadas>(entity =>
        {
            entity.HasKey(e => e.IdNotificacionEnviada).HasName("PK__Notifica__667E3C08D30DEE6C");

            entity.Property(e => e.IdNotificacionEnviada).HasColumnName("idNotificacionEnviada");
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.FechaEnvio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdNotificacion).HasColumnName("idNotificacion");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");

            entity.HasOne(d => d.IdNotificacionNavigation).WithMany(p => p.NotificacionesEnviadas)
                .HasForeignKey(d => d.IdNotificacion)
                .HasConstraintName("FK__Notificac__idNot__45F365D3");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.NotificacionesEnviadas)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__Notificac__idUsu__46E78A0C");
        });

        modelBuilder.Entity<PreguntasFrecuentes>(entity =>
        {
            entity.HasKey(e => e.IdPreguntaFrecuente).HasName("PK__Pregunta__3AC62B8763F4F43E");

            entity.Property(e => e.IdPreguntaFrecuente).HasColumnName("idPreguntaFrecuente");
            entity.Property(e => e.Categoria).HasMaxLength(100);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Pregunta).HasMaxLength(255);
        });

        modelBuilder.Entity<Recursos>(entity =>
        {
            entity.HasKey(e => e.IdRecurso).HasName("PK__Recursos__14E4BF4E103EBA43");

            entity.Property(e => e.IdRecurso).HasColumnName("idRecurso");
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Icono).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Url).HasMaxLength(255);
        });

        modelBuilder.Entity<RespuestasChatbot>(entity =>
        {
            entity.HasKey(e => e.IdRespuestaChatbot).HasName("PK__Respuest__D1C7025D53C545DB");

            entity.Property(e => e.IdRespuestaChatbot).HasColumnName("idRespuestaChatbot");
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Destinatarios).HasMaxLength(255);
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdCreadoPor).HasColumnName("idCreadoPor");
            entity.Property(e => e.Titulo).HasMaxLength(100);

            entity.HasOne(d => d.IdCreadoPorNavigation).WithMany(p => p.RespuestasChatbot)
                .HasForeignKey(d => d.IdCreadoPor)
                .HasConstraintName("FK__Respuesta__idCre__35BCFE0A");
        });

        modelBuilder.Entity<Roles>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Roles__3C872F769B307668");

            entity.Property(e => e.IdRol).HasColumnName("idRol");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.NombreRol).HasMaxLength(50);
        });

        modelBuilder.Entity<Supervisores>(entity =>
        {
            entity.HasKey(e => e.IdSupervisor).HasName("PK__Supervis__EA6B8EE7157D29A3");

            entity.Property(e => e.IdSupervisor).HasColumnName("idSupervisor");
            entity.Property(e => e.Cargo).HasMaxLength(100);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Disponible).HasDefaultValue(true);
            entity.Property(e => e.FotoUrl).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__645723A67FE21667");

            entity.HasIndex(e => e.Correo, "UQ__Usuarios__60695A19A5D96DC1").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Apellido).HasMaxLength(100);
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FotoUrl).HasMaxLength(255);
            entity.Property(e => e.IdRol).HasColumnName("idRol");
            entity.Property(e => e.IdSupervisor).HasColumnName("idSupervisor");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__Usuarios__idRol__2A4B4B5E");

            entity.HasOne(d => d.IdSupervisorNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdSupervisor)
                .HasConstraintName("FK__Usuarios__idSupe__2B3F6F97");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
