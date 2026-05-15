using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class Carpeta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        // Las carpetas pueden depender de un banco (opcional)
        public int? BancoId { get; set; }
        [ForeignKey("BancoId")]
        public Banco Banco { get; set; }

        // Las carpetas pueden estar dentro de otras carpetas (opcional)
        public int? CarpetaPadreId { get; set; }
        [ForeignKey("CarpetaPadreId")]
        public Carpeta CarpetaPadre { get; set; }
        
        // Relaciones para navegar en el código
        public ICollection<Carpeta> Subcarpetas { get; set; }
        public ICollection<Archivo> Archivos { get; set; }
    }
}