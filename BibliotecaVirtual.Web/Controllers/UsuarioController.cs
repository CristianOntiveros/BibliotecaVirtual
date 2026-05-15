using Microsoft.AspNetCore.Mvc;
using BibliotecaVirtual.Web.Services;
using BibliotecaVirtual.Web.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using BibliotecaVirtual.Web.Data;
using BibliotecaVirtual.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore; 




namespace BibliotecaVirtual.Web.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService, ApplicationDbContext context)
        {
            _usuarioService = usuarioService;
            _context = context;
        }

        
        // Listado de usuarios
        public async Task<IActionResult> Index()
        {
            if (!User.IsInRole("Administrador de Biblioteca") && !User.IsInRole("Gerente de Universidad"))
            {
                //Si no es ninguno de los dos, le denegamos el acceso visual o lo redirigimos
                return RedirectToAction("Index", "Home"); 
            }

            // 2. Si pasó la validación, obtenemos los datos
            var usuarios = await _usuarioService.ObtenerTodosAsync();
            return View(usuarios);
        }

        public IActionResult Crear()
        {
            var model = new UsuarioViewModel
            {
                Perfiles = new SelectList(_context.Perfiles, "Id", "Nombre")
            };
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador de Biblioteca,Gerente de Universidad")]
        public async Task<IActionResult> Crear(UsuarioViewModel model)
        {
            if (ModelState.IsValid)
            {
                var nuevoUsuario = new Usuario
                {
                    NombreCompleto = model.NombreCompleto,
                    Correo = model.Correo,
                    NombreUsuario = model.NombreUsuario,
                    PerfilId = model.PerfilId,
                    Password = model.Password, // Se guarda la contraseña del ViewModel
                    Activo = true
                };

                await _usuarioService.CrearUsuarioAsync(nuevoUsuario);
                return RedirectToAction(nameof(Index));
            }
            
            // Si falla, recargamos los perfiles para el select
            ViewBag.PerfilId = new SelectList(await _context.Perfiles.ToListAsync<Perfil>(), "Id", "Nombre");
            return View(model);
        }

    }
}