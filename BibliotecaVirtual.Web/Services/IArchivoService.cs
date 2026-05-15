using BibliotecaVirtual.Web.Models.Entities;

namespace BibliotecaVirtual.Web.Services
{
    public interface IArchivoService
    {
        Task<bool> SubirArchivoAsync(Archivo archivo, IFormFile file);
        Task<byte[]> DescargarArchivoAsync(int id);
        Task<bool> EliminarLogicoAsync(int id, string usuarioId);
    }
}