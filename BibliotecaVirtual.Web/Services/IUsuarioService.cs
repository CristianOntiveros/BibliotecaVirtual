using BibliotecaVirtual.Web.Models.Entities;

namespace BibliotecaVirtual.Web.Services
{
    public interface IUsuarioService
    {
        Task<bool> CrearUsuarioAsync(Usuario usuario);
        Task<bool> InactivarUsuarioAsync(string correo);
        Task<IEnumerable<Usuario>> ObtenerTodosAsync();
    }
}