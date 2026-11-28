
using AutenticacionSegura.Models;
using AutenticacionSegura.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Obtener todos los usuarios
        public async Task<List<UsuarioAdministracionViewModel>>
            ObtenerUsuariosAsync()
        {
            var usuarios = await _userManager.Users
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            var listaUsuarios =
                new List<UsuarioAdministracionViewModel>();

            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);

                listaUsuarios.Add(new UsuarioAdministracionViewModel
                {
                    Id = usuario.Id,
                    NombreCompleto = usuario.NombreCompleto,
                    Email = usuario.Email ?? string.Empty,
                    Rol = string.Join(", ", roles),
                    EstaActivo = usuario.EstaActivo
                });
            }

            return listaUsuarios;
        }

        // Activar o desactivar una cuenta
        public async Task<bool> CambiarEstadoUsuarioAsync(
            string idUsuario,
            string idAdministrador)
        {
            var usuario = await _userManager.FindByIdAsync(idUsuario);

            if (usuario == null)
                return false;

            // Impedir que el administrador se desactive a sí mismo
            if (usuario.Id == idAdministrador && usuario.EstaActivo)
                return false;

            // Proteger al último administrador activo
            if (usuario.EstaActivo &&
                await EsUltimoAdministradorActivo(usuario))
                return false;

            usuario.EstaActivo = !usuario.EstaActivo;

            var resultado = await _userManager.UpdateAsync(usuario);

            return resultado.Succeeded;
        }

        // Cambiar el rol de un usuario
        public async Task<(bool Exito, string Mensaje)>
            CambiarRolUsuarioAsync(
                string idUsuario,
                string nuevoRol,
                string idAdministrador)
        {
            var rolesPermitidos = new[] { "Cliente", "Administrador" };

            if (!rolesPermitidos.Contains(nuevoRol))
                return (false, "El rol seleccionado no es válido.");

            if (!await _roleManager.RoleExistsAsync(nuevoRol))
                return (false, "El rol seleccionado no existe.");

            var usuario = await _userManager.FindByIdAsync(idUsuario);

            if (usuario == null)
                return (false, "No se encontró el usuario.");

            // Impedir modificar el propio rol
            if (usuario.Id == idAdministrador)
                return (false, "No puedes modificar tu propio rol.");

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            if (rolesActuales.Contains(nuevoRol))
                return (true, "El usuario ya tiene asignado ese rol.");

            // Proteger al último administrador activo
            if (rolesActuales.Contains("Administrador") &&
                nuevoRol == "Cliente" &&
                usuario.EstaActivo &&
                await EsUltimoAdministradorActivo(usuario))
            {
                return (false,
                    "No puedes quitar el rol al último administrador activo.");
            }

            // Agregar el nuevo rol
            var resultadoAgregar = await _userManager.AddToRoleAsync(
                usuario,
                nuevoRol);

            if (!resultadoAgregar.Succeeded)
                return (false, "No se pudo asignar el nuevo rol.");

            // Eliminar los roles anteriores
            var rolesEliminados = new List<string>();

            foreach (var rol in rolesActuales)
            {
                var resultadoEliminar =
                    await _userManager.RemoveFromRoleAsync(usuario, rol);

                if (!resultadoEliminar.Succeeded)
                {
                    // Intentar restaurar los roles anteriores
                    foreach (var rolAnterior in rolesEliminados)
                    {
                        await _userManager.AddToRoleAsync(
                            usuario, rolAnterior);
                    }

                    await _userManager.RemoveFromRoleAsync(
                        usuario, nuevoRol);

                    return (false,
                        "No se pudieron eliminar todos los roles anteriores.");
                }

                rolesEliminados.Add(rol);
            }

            return (true,
                "El rol del usuario se actualizó correctamente.");
        }

        // Comprobar si es el último administrador activo
        private async Task<bool> EsUltimoAdministradorActivo(
            ApplicationUser usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);

            if (!roles.Contains("Administrador"))
                return false;

            var administradores =
                await _userManager.GetUsersInRoleAsync("Administrador");

            var administradoresActivos =
                administradores.Count(u => u.EstaActivo);

            return administradoresActivos <= 1;
        }
    }
}
