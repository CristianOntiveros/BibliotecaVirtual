using BibliotecaVirtual.Web.Data;
using BibliotecaVirtual.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Web.Services
{
    public class CarpetaService : ICarpetaService
    {
        private readonly ApplicationDbContext _context;

        public CarpetaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Carpeta>> ObtenerRaizAsync()
        {
            
            return await _context.Carpetas
                .Where(c => c.CarpetaPadreId == null)
                .ToListAsync();
        }

        public async Task<Carpeta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Carpetas
                .Include(c => c.Subcarpetas)
                .Include(c => c.Archivos.Where(a => a.Activo)) // Solo archivos activos 
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CrearCarpetaAsync(Carpeta carpeta)
        {
            _context.Carpetas.Add(carpeta);
            await _context.SaveChangesAsync();
        }
    }
}