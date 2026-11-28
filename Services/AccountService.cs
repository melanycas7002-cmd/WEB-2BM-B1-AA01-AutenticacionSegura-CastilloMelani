
using AutenticacionSegura.Data;
using AutenticacionSegura.Models;
using AutenticacionSegura.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // Registrar un nuevo usuario
        public async Task<IdentityResult> RegistrarUsuarioAsync(
            RegistroViewModel modelo)
        {
            var usuario = new ApplicationUser
            {
                UserName = modelo.Email,
                Email = modelo.Email,
                NombreCompleto = modelo.NombreCompleto,
                EstaActivo = true
            };

            var resultado = await _userManager.CreateAsync(
                usuario,
                modelo.Password);

            if (resultado.Succeeded)
            {
                var resultadoRol = await _userManager.AddToRoleAsync(
                    usuario,
                    "Cliente");

                if (!resultadoRol.Succeeded)
                {
                    await _userManager.DeleteAsync(usuario);
                    return resultadoRol;
                }
            }

            return resultado;
        }

        // Buscar usuario por correo
        public async Task<ApplicationUser?> BuscarUsuarioPorCorreoAsync(
            string correo)
        {
            return await _userManager.FindByEmailAsync(correo);
        }

        // Comprobar si el usuario está activo
        public async Task<bool> UsuarioEstaActivoAsync(string correo)
        {
            var usuario = await _userManager.FindByEmailAsync(correo);

            return usuario != null && usuario.EstaActivo;
        }

        // Cambiar contraseña
        public async Task<IdentityResult> CambiarPasswordAsync(
            ApplicationUser usuario,
            string passwordActual,
            string passwordNuevo)
        {
            return await _userManager.ChangePasswordAsync(
                usuario,
                passwordActual,
                passwordNuevo);
        }

        // Generar token de recuperación
        public async Task<string> GenerarTokenRecuperacionAsync(
            ApplicationUser usuario)
        {
            return await _userManager.GeneratePasswordResetTokenAsync(
                usuario);
        }

        // Restablecer contraseña
        public async Task<IdentityResult> RestablecerPasswordAsync(
            ApplicationUser usuario,
            string token,
            string passwordNuevo)
        {
            return await _userManager.ResetPasswordAsync(
                usuario,
                token,
                passwordNuevo);
        }
    }
}
