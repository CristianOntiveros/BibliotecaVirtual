using Microsoft.AspNetCore.Mvc;
using BibliotecaVirtual.Web.Services;
using BibliotecaVirtual.Web.Models.Entities;
using BibliotecaVirtual.Web.Models.ViewModels;

namespace BibliotecaVirtual.Web.Controllers
{
    public class CarpetasController : Controller
    {
        private readonly ICarpetaService _carpetaService;

        public CarpetasController(ICarpetaService carpetaService)
        {
            _carpetaService = carpetaService;
        }

        
        public async Task<IActionResult> Index(int? id)
        {
            if (id == null)
            {
                var raiz = await _carpetaService.ObtenerRaizAsync();
                ViewBag.NombreCarpeta = "Biblioteca Virtual";
                return View(raiz);
            }

            // Obtenemos la carpeta con sus archivos incluidos
            var carpeta = await _carpetaService.ObtenerPorIdAsync(id.Value);
            if (carpeta == null) return NotFound();

            ViewBag.NombreCarpeta = carpeta.Nombre;
            ViewBag.CarpetaActualId = carpeta.Id;
            ViewBag.Archivos = carpeta.Archivos; 

            return View(carpeta.Subcarpetas);
        }

        public IActionResult Crear(int? padreId)
        {
            var model = new CarpetaViewModel { CarpetaPadreId = padreId };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CarpetaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var nuevaCarpeta = new Carpeta
                {
                    Nombre = model.Nombre,
                    CarpetaPadreId = model.CarpetaPadreId
                };

                await _carpetaService.CrearCarpetaAsync(nuevaCarpeta);
                return RedirectToAction(nameof(Index), new { id = model.CarpetaPadreId });
            }
            return View(model);
        }
    }
}