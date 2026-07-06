using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Auditoria;
using SIGEBI.Domain.Entities.Catalogo;
using SIGEBI.Domain.Entities.Notificaciones;
using SIGEBI.Domain.Entities.Penalidades;
using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Domain.Entities.Usuarios;

namespace SIGEBI.Persistence.Context
{
    public class SIGEBIContext : DbContext
    {
        public SIGEBIContext(DbContextOptions<SIGEBIContext> options) : base(options)
        {
        }

        public DbSet<TipoUsuario> TipoUsuarios { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<RecursoBibliografico> RecursosBibliograficos { get; set; }
        public DbSet<RecursoAutor> RecursosAutores { get; set; }
        public DbSet<Ejemplar> Ejemplares { get; set; }
        public DbSet<HistorialEjemplar> HistorialesEjemplares { get; set; }

        public DbSet<SolicitudPrestamo> SolicitudesPrestamo { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        public DbSet<Penalidad> Penalidades { get; set; }

        public DbSet<Notificacion> Notificaciones { get; set; }

        public DbSet<RegistroAuditoria> RegistrosAuditoria { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuarios
            modelBuilder.Entity<TipoUsuario>().ToTable("TipoUsuario", "Usuarios");
            modelBuilder.Entity<Usuario>().ToTable("Usuario", "Usuarios");

            // Catálogo
            modelBuilder.Entity<Categoria>().ToTable("Categoria", "Catalogo");
            modelBuilder.Entity<Autor>().ToTable("Autor", "Catalogo");
            modelBuilder.Entity<RecursoBibliografico>().ToTable("RecursoBibliografico", "Catalogo");
            modelBuilder.Entity<RecursoAutor>().ToTable("RecursoAutor", "Catalogo");
            modelBuilder.Entity<Ejemplar>().ToTable("Ejemplar", "Catalogo");
            modelBuilder.Entity<HistorialEjemplar>().ToTable("HistorialEjemplar", "Catalogo");

            // Préstamos
            modelBuilder.Entity<SolicitudPrestamo>().ToTable("SolicitudPrestamo", "Prestamos");
            modelBuilder.Entity<Prestamo>().ToTable("Prestamo", "Prestamos");

            // Penalidades
            modelBuilder.Entity<Penalidad>().ToTable("Penalidad", "Penalidades");

            // Notificaciones
            modelBuilder.Entity<Notificacion>().ToTable("Notificacion", "Notificaciones");

            // Auditoría
            modelBuilder.Entity<RegistroAuditoria>().ToTable("RegistroAuditoria", "Auditoria");

            // Tabla puente: RecursoAutor
            modelBuilder.Entity<RecursoAutor>()
                .HasKey(x => new { x.RecursoBibliograficoId, x.AutorId });
        }
    }
}
