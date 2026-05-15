using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class LogArchivo
    {
        [Key]
        public int Id { get; set; }
        public string Accion { get; set; } // Crear, Editar, Eliminar, Descargar
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string UsuarioId { get; set; } // Quien subió el archivo
        public int ArchivoId { get; set; }
    }
}