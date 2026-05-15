using BibliotecaVirtual.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Web.Services
{
    public class FileCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _storagePath;

        public FileCleanupService(IServiceProvider serviceProvider, IWebHostEnvironment env)
        {
            _serviceProvider = serviceProvider;
            _storagePath = Path.Combine(env.ContentRootPath, "Storage");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    
                    // Buscamos archivos inactivos cuya fecha de eliminación fue hace más de 2 minutos para que sean borrados físicamente
                    var tiempoLimite = DateTime.Now.AddMinutes(-2);
                    var archivosParaBorrar = await context.Archivos
                        .Where(a => !a.Activo && a.FechaEliminacion <= tiempoLimite)
                        .ToListAsync();

                    foreach (var archivo in archivosParaBorrar)
                    {
                        // Borrado físico del archivo en disco 
                        var rutaCompleta = Path.Combine(_storagePath, archivo.RutaFisica);
                        if (File.Exists(rutaCompleta)) File.Delete(rutaCompleta);

                        // Se borran definitivamente de la base de datos
                        context.Archivos.Remove(archivo);
                    }

                    if (archivosParaBorrar.Any()) await context.SaveChangesAsync();
                }

                //Esperar 30 segundos 
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}