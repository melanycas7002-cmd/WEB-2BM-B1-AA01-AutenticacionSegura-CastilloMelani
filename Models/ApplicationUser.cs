
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;

        public bool EstaActivo { get; set; } = true;
    }
}
