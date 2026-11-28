
using AutenticacionSegura.Models;
using AutenticacionSegura.ViewModels;
using AutenticacionSegura.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace AutenticacionSegura.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAccountService _accountService;
        private readonly IEmailService _emailService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IAccountService accountService,
            IEmailService emailService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _accountService = accountService;
            _emailService = emailService;
            _logger = logger;
        }

        // REGISTRO
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            modelo.Email = modelo.Email.Trim();
            modelo.NombreCompleto = modelo.NombreCompleto.Trim();

            var resultado = await _accountService.RegistrarUsuarioAsync(modelo);

            if (resultado.Succeeded)
            {
                var usuario = await _accountService.BuscarUsuarioPorCorreoAsync(
                    modelo.Email);

                if (usuario != null)
                    await _signInManager.SignInAsync(usuario, false);

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(modelo);
        }

        // INICIO DE SESIÓN
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var correo = modelo.Email.Trim();

            var usuario = await _accountService.BuscarUsuarioPorCorreoAsync(
                correo);

            if (usuario == null || !usuario.EstaActivo)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo electrónico o contraseña incorrectos.");

                return View(modelo);
            }

            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName!,
                modelo.Password,
                modelo.Recordarme,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
                return RedirectToAction("Index", "Home");

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tu cuenta está bloqueada temporalmente. Inténtalo más tarde.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Correo electrónico o contraseña incorrectos.");
            }

            return View(modelo);
        }

        // CERRAR SESIÓN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        // PERFIL
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Challenge();

            var roles = await _userManager.GetRolesAsync(usuario);

            var modelo = new PerfilViewModel
            {
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Roles = roles.ToList(),
                EstaActivo = usuario.EstaActivo
            };

            return View(modelo);
        }

        // MOSTRAR FORMULARIO DE CAMBIO DE CONTRASEÑA
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // CAMBIAR CONTRASEÑA
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            CambiarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Challenge();

            var resultado = await _accountService.CambiarPasswordAsync(
                usuario,
                modelo.PasswordActual,
                modelo.PasswordNueva);

            if (resultado.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(usuario);

                TempData["Mensaje"] =
                    "Tu contraseña se actualizó correctamente.";

                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(modelo);
        }

        // MOSTRAR FORMULARIO DE RECUPERACIÓN
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // ENVIAR CORREO DE RECUPERACIÓN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            RecuperarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _accountService.BuscarUsuarioPorCorreoAsync(
                modelo.Email.Trim());

            if (usuario != null && usuario.EstaActivo)
            {
                try
                {
                    var token =
                        await _accountService.GenerarTokenRecuperacionAsync(
                            usuario);

                    var tokenCodificado = WebEncoders.Base64UrlEncode(
                        Encoding.UTF8.GetBytes(token));

                    var enlace = Url.Action(
                        nameof(ResetPassword),
                        "Account",
                        new
                        {
                            email = usuario.Email,
                            token = tokenCodificado
                        },
                        Request.Scheme);

                    string mensaje =
                        $"Hola {usuario.NombreCompleto},\n\n" +
                        "Recibimos una solicitud para restablecer tu contraseña.\n\n" +
                        "Ingresa al siguiente enlace para crear una nueva contraseña:\n\n" +
                        $"{enlace}\n\n" +
                        "Si no solicitaste este cambio, puedes ignorar este mensaje.";

                    await _emailService.EnviarCorreoAsync(
                        usuario.Email!,
                        "Recuperación de contraseña - AutoCheck",
                        mensaje);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error al enviar el correo de recuperación.");
                }
            }

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        // CONFIRMACIÓN DE SOLICITUD
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // MOSTRAR FORMULARIO PARA RESTABLECER CONTRASEÑA
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrWhiteSpace(token) ||
                string.IsNullOrWhiteSpace(email))
            {
                return BadRequest();
            }

            var modelo = new RestablecerPasswordViewModel
            {
                Token = token,
                Email = email
            };

            return View(modelo);
        }

        // RESTABLECER CONTRASEÑA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            RestablecerPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _accountService.BuscarUsuarioPorCorreoAsync(
                modelo.Email.Trim());

            if (usuario == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "El enlace no es válido o ha caducado.");

                return View(modelo);
            }

            try
            {
                var token = Encoding.UTF8.GetString(
                    WebEncoders.Base64UrlDecode(modelo.Token));

                var resultado =
                    await _accountService.RestablecerPasswordAsync(
                        usuario,
                        token,
                        modelo.Password);

                if (resultado.Succeeded)
                {
                    return RedirectToAction(
                        nameof(ResetPasswordConfirmation));
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }
            }
            catch (FormatException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "El enlace de recuperación no es válido.");
            }

            return View(modelo);
        }

        // CONFIRMACIÓN DE RESTABLECIMIENTO
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        // ACCESO DENEGADO
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}