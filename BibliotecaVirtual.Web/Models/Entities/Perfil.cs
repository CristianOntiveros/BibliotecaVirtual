using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class Perfil
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Nombre { get; set; } 
    }
}