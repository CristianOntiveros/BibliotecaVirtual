using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.ViewModels
{
    public class CarpetaViewModel
    {
        [Required(ErrorMessage = "El nombre de la carpeta es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        public int? CarpetaPadreId { get; set; }
    }
}