using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class Banco
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Nombre { get; set; }
    }
}