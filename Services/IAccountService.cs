using Microsoft.AspNetCore.Identity;
using AutenticacionSegura.Models;
using AutenticacionSegura.ViewModels;

namespace AutenticacionSegura.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegistrarUsuarioAsync(RegistroViewModel modelo);

        Task<ApplicationUser?> BuscarUsuarioPorCorreoAsync(string correo);

        Task<bool> UsuarioEstaActivoAsync(string correo);

        Task<IdentityResult> CambiarPasswordAsync(
            ApplicationUser usuario,
            string passwordActual,
            string passwordNuevo);

        Task<string> GenerarTokenRecuperacionAsync(ApplicationUser usuario);

        Task<IdentityResult> RestablecerPasswordAsync(
            ApplicationUser usuario,
            string token,
            string passwordNuevo);
    }
}
