using BibliotecaVirtual.Web.Data;
using BibliotecaVirtual.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Web.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _context;

        public UsuarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CrearUsuarioAsync(Usuario usuario)
        {
            //Se revisa si ya existe un usuario con ese correo
            var existe = await _context.Usuarios.AnyAsync(u => u.Correo == usuario.Correo);
            
            if (existe)
            {
                return false; 
            }

            //Si no existe, lo marcamos como activo y lo guardamos
            usuario.Activo = true; 
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
        {
            return await _context.Usuarios.Include(u => u.Perfil).ToListAsync();
        }

        public async Task<bool> InactivarUsuarioAsync(string correo)
        {
            var usuario = await _context.Usuarios.FindAsync(correo);
            if (usuario == null) return false;

            usuario.Activo = false; //Solo se podrá inactivar el usuario, no eliminarlo
            await _context.SaveChangesAsync();
            return true;
        }
    }
}