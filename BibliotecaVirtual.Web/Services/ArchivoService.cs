using BibliotecaVirtual.Web.Data;
using BibliotecaVirtual.Web.Models.Entities;
using BibliotecaVirtual.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Web.Services
{
    public class ArchivoService : IArchivoService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _storagePath;

        public ArchivoService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            // La carpeta "Storage" se encuentra en la raíz del proyecto, aqui se guardaran los archivos
            _storagePath = Path.Combine(env.ContentRootPath, "Storage");
            
            if (!Directory.Exists(_storagePath)) Directory.CreateDirectory(_storagePath);
        }

        public async Task<bool> SubirArchivoAsync(Archivo archivo, IFormFile file)
        {
            //extensiones permitidas 
            var extension = Path.GetExtension(file.FileName).ToLower();
            string[] permitidos = { ".pdf", ".docx", ".pptx", ".xlsx", ".mov", ".mp3", ".avi" };
            
            if (!permitidos.Contains(extension)) return false;

            // 2. Generar nombre único para evitar sobrescribir archivos
            var nombreFisico = $"{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(_storagePath, nombreFisico);

            //Guardar físicamente
            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            //Guardar metadatos en BD
            archivo.RutaFisica = nombreFisico;
            archivo.Extension = extension;
            archivo.TamanoBytes = file.Length;

            var log = new LogArchivo 
            { 
                Accion = "Crear", 
                UsuarioId = archivo.UsuarioCreacionId, 
                ArchivoId = archivo.Id 
            };
            _context.LogsArchivos.Add(log);
            await _context.SaveChangesAsync();
            
            _context.Archivos.Add(archivo);
            await _context.SaveChangesAsync();
            return true;


        }

        public async Task<byte[]> DescargarArchivoAsync(int id)
        {
            var archivo = await _context.Archivos.FindAsync(id);
            if (archivo == null) return null;

            var path = Path.Combine(_storagePath, archivo.RutaFisica);
            return await File.ReadAllBytesAsync(path);
        }

        public async Task<bool> EliminarLogicoAsync(int id, string usuarioId)
        {
            var archivo = await _context.Archivos.FindAsync(id);
            if (archivo == null) return false;

            archivo.Activo = false; // Eliminación lógica 
            archivo.FechaEliminacion = DateTime.Now;
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}