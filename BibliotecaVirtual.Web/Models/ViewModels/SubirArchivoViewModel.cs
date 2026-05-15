using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.ViewModels
{
    public class SubirArchivoViewModel
    {
        [Required, StringLength(50)] // Regla de máximo 50 caracteres [cite: 29]
        public string Nombre { get; set; }

        [StringLength(500)] // Regla de máximo 500 caracteres [cite: 30]
        public string Descripcion { get; set; }

        [Required]
        public int CarpetaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un archivo")]
        public IFormFile ArchivoFisico { get; set; }
    }
}