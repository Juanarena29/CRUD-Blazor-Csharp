using Microsoft.EntityFrameworkCore;

using CE.Aplicacion.Entidades;

namespace CE.Repositorios
{

    public class RepositorioContext : DbContext
    {
#nullable disable
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<EventoDeportivo> Eventos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<UsuarioPermiso> UsuarioPermisos { get; set; }
#nullable restore

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=RepositorioProyecto.sqlite");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UsuarioPermiso>()
                .HasKey(up => new { up.UsuarioId, up.Permiso });

            modelBuilder.Entity<UsuarioPermiso>()
                .HasOne(up => up.Usuario)
                .WithMany(u => u.UsuarioPermisos)
                .HasForeignKey(up => up.UsuarioId);

            modelBuilder.Entity<UsuarioPermiso>()
                .Property(up => up.Permiso)
                .HasConversion<string>();

        }
    }
}
