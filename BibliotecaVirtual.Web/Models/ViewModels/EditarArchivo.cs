using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.ViewModels
{
    public class EditarArchivoViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public int CarpetaId { get; set; }
    }
}