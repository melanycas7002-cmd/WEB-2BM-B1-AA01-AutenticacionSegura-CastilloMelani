
using AutenticacionSegura.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    // Solamente los administradores pueden acceder
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // Mostrar la lista de usuarios
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _adminService.ObtenerUsuariosAsync();

            return View(usuarios);
        }

        // Activar o desactivar una cuenta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(string id)
        {
            var idAdministrador = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idAdministrador))
            {
                TempData["Error"] = "No se pudo identificar al administrador.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _adminService.CambiarEstadoUsuarioAsync(
                id,
                idAdministrador);

            if (resultado)
            {
                TempData["Mensaje"] =
                    "El estado de la cuenta se actualizó correctamente.";
            }
            else
            {
                TempData["Error"] =
                    "No se pudo cambiar el estado. Comprueba que el usuario exista y que no sea el último administrador activo ni tu propia cuenta.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Cambiar el rol de un usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(
            string id,
            string nuevoRol)
        {
            var idAdministrador = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idAdministrador))
            {
                TempData["Error"] = "No se pudo identificar al administrador.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _adminService.CambiarRolUsuarioAsync(
                id,
                nuevoRol,
                idAdministrador);

            if (resultado.Exito)
            {
                TempData["Mensaje"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
