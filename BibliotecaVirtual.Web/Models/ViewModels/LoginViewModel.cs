using System.ComponentModel.DataAnnotations;

namespace BibliotecaVirtual.Web.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Correo { get; set; }
        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }
}