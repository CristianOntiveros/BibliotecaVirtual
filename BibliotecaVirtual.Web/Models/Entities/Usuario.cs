using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class Usuario
    {
        [Key] 
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(50)]
        public string? NombreUsuario { get; set; }

        public bool Activo { get; set; } = true;

        public int PerfilId { get; set; }
        
        [ForeignKey("PerfilId")]
        public Perfil Perfil { get; set; }

        [Required]
        public string Password { get; set; }
    }
}