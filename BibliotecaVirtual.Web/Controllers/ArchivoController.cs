using Microsoft.AspNetCore.Mvc;
using BibliotecaVirtual.Web.Services;
using BibliotecaVirtual.Web.Models.ViewModels;
using BibliotecaVirtual.Web.Models.Entities;
using BibliotecaVirtual.Web.Models.Enums;
using BibliotecaVirtual.Web.Data;

namespace BibliotecaVirtual.Web.Controllers
{
    public class ArchivosController : Controller
    {
        private readonly IArchivoService _archivoService;
        private readonly ICarpetaService _carpetaService;
        private readonly ApplicationDbContext _context;

        public ArchivosController(IArchivoService archivoService, ICarpetaService carpetaService, ApplicationDbContext context)
        {
            _archivoService = archivoService;
            _carpetaService = carpetaService;
            _context = context;
        }

        // Muestra el formulario de subida
        public IActionResult Subir(int carpetaId)
        {
            var model = new SubirArchivoViewModel { CarpetaId = carpetaId };
            return View(model);
        }

        // Procesa la subida del archivo
        [HttpPost]
        public async Task<IActionResult> Subir(SubirArchivoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var extension = Path.GetExtension(model.ArchivoFisico.FileName).ToLower();
                var tipo = extension switch
                {
                    ".mp3" => TipoArchivo.Audio,
                    ".mov" or ".avi" => TipoArchivo.Video,
                    _ => TipoArchivo.Documento
                };

                var nuevoArchivo = new Archivo
                {
                    Nombre = model.Nombre,
                    Descripcion = model.Descripcion,
                    CarpetaId = model.CarpetaId,
                    Tipo = tipo,
                    UsuarioCreacionId = "admin@universidad.edu",
                    FechaCreacion = DateTime.Now,
                    Activo = true // [cite: 32]
                };

                var exito = await _archivoService.SubirArchivoAsync(nuevoArchivo, model.ArchivoFisico);
                
                if (exito) 
                {
                    return RedirectToAction("Index", "Carpetas", new { id = model.CarpetaId });
                }

                ModelState.AddModelError("ArchivoFisico", "Extensión de archivo no permitida.");
            }
            return View(model);
        }

        public async Task<IActionResult> Descargar(int id)
        {
            var archivo = await _context.Archivos.FindAsync(id);
            if (archivo == null || !archivo.Activo) return NotFound();

            var contenido = await _archivoService.DescargarArchivoAsync(id);
            if (contenido == null) return NotFound();

            return File(contenido, "application/octet-stream", archivo.Nombre + archivo.Extension);
        }

        //Se muestra el formulario de edición
        public async Task<IActionResult> Editar(int id)
        {
            var archivo = await _context.Archivos.FindAsync(id);
            if (archivo == null) return NotFound();

            var model = new EditarArchivoViewModel
            {
                Id = archivo.Id,
                Nombre = archivo.Nombre,
                Descripcion = archivo.Descripcion,
                CarpetaId = archivo.CarpetaId
            };
            return View(model);
        }

        // Procesa el cambio
        [HttpPost]
        public async Task<IActionResult> Editar(EditarArchivoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var archivo = await _context.Archivos.FindAsync(model.Id);
                if (archivo == null) return NotFound();

                archivo.Nombre = model.Nombre;
                archivo.Descripcion = model.Descripcion;

                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Carpetas", new { id = archivo.CarpetaId });
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var archivo = await _context.Archivos.FindAsync(id);
            if (archivo == null) return NotFound();

            //Se marca como inactivo y registra la fecha de eliminación
            archivo.Activo = false;
            archivo.FechaEliminacion = DateTime.Now;

            await _context.SaveChangesAsync();
            
            //Retorna a la vista de la carpeta que contenía el archivo
            return RedirectToAction("Index", "Carpetas", new { id = archivo.CarpetaId });
        }
            }
}