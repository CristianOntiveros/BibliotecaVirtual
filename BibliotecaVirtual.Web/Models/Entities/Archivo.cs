using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BibliotecaVirtual.Web.Models.Enums;

namespace BibliotecaVirtual.Web.Models.Entities
{
    public class Archivo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)] // máximo 50 caracteres
        public string Nombre { get; set; }

        [StringLength(500)] // máximo 500 caracteres
        public string Descripcion { get; set; }

        [Required]
        public TipoArchivo Tipo { get; set; } 

        [Required]
        public string Extension { get; set; } 
        
        public long TamanoBytes { get; set; }

        [Required]
        public string RutaFisica { get; set; } 

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        public string UsuarioCreacionId { get; set; }
        [ForeignKey("UsuarioCreacionId")]
        public Usuario UsuarioCreacion { get; set; }

        public bool Activo { get; set; } = true; 

        public DateTime? FechaEliminacion { get; set; } 

        public int CarpetaId { get; set; }
        [ForeignKey("CarpetaId")]
        public Carpeta Carpeta { get; set; }
    }
}