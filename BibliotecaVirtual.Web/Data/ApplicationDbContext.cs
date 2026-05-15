using Microsoft.EntityFrameworkCore;
using BibliotecaVirtual.Web.Models.Entities;

namespace BibliotecaVirtual.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Aquí registramos las tablas
        public DbSet<Perfil> Perfiles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<Carpeta> Carpetas { get; set; }
        public DbSet<Archivo> Archivos { get; set; }
        public DbSet<LogArchivo> LogsArchivos { get; set; }
        public DbSet<HistorialUsuario> HistorialUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            //El correo tiene que ser clave primeria para el usuario
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.Correo);
        }
    }
}