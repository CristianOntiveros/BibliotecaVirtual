using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class HistorialUsuario
    {
        [Key]
        public int Id { get; set; }
        public string Accion { get; set; } // Crear, Inactivar, Asignar
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string UsuarioAfectado { get; set; }
        public string UsuarioRealizaAccion { get; set; }
    }
}