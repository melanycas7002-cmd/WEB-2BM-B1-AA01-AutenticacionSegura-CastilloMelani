
using System.ComponentModel.DataAnnotations;

namespace AutenticacionSegura.ViewModels
{
    public class PerfilViewModel
    {
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Rol del usuario")]
        public IList<string> Roles { get; set; } = new List<string>();

        [Display(Name = "Cuenta activa")]
        public bool EstaActivo { get; set; }
    }
}
