using BibliotecaVirtual.Web.Models.Entities;
using System.Linq;

namespace BibliotecaVirtual.Web.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
           
            context.Database.EnsureCreated();

            if (!context.Perfiles.Any())
            {
                var perfiles = new Perfil[]
                {
                    new Perfil { Nombre = "Administrador de Biblioteca" },
                    new Perfil { Nombre = "Gerente de Universidad" },
                    new Perfil { Nombre = "Asistente de Biblioteca" },
                    new Perfil { Nombre = "Empleado" }
                };
                context.Perfiles.AddRange(perfiles);
                context.SaveChanges();
            }

            if (!context.Carpetas.Any())
            {
                var carpetasBase = new Carpeta[]
                {
                    new Carpeta { Nombre = "Capacitaciones" },
                    new Carpeta { Nombre = "Comunicados" },
                    new Carpeta { Nombre = "Avisos" }
                };
                context.Carpetas.AddRange(carpetasBase);
                context.SaveChanges();
            }
            
            
            var adminEmail = "admin@universidad.edu";
            var adminUsuario = context.Usuarios.FirstOrDefault(u => u.Correo == adminEmail);

            if (adminUsuario == null)
            {
                var adminPerfil = context.Perfiles.First(p => p.Nombre == "Administrador de Biblioteca");
                context.Usuarios.Add(new Usuario 
                { 
                    Correo = adminEmail, 
                    NombreCompleto = "Administrador Sistema", 
                    NombreUsuario = "admin", 
                    PerfilId = adminPerfil.Id,
                    Password = "admin123", 
                    Activo = true 
                });
            }
            else
            {
                //Valida que el perfil del usuario admin sea el correcto y que esta activo
                adminUsuario.Password = "admin123";
                adminUsuario.Activo = true; 
            }

            context.SaveChanges();
        }
    }
}