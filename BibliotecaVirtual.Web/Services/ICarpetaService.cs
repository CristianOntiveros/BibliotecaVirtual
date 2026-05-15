using BibliotecaVirtual.Web.Models.Entities;

namespace BibliotecaVirtual.Web.Services
{
    public interface ICarpetaService
    {
        Task<IEnumerable<Carpeta>> ObtenerRaizAsync();
        Task<Carpeta?> ObtenerPorIdAsync(int id);
        Task CrearCarpetaAsync(Carpeta carpeta);
    }
}