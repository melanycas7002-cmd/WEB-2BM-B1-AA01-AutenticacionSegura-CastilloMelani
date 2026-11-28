
using System.ComponentModel.DataAnnotations;

namespace AutenticacionSegura.ViewModels
{
    public class RestablecerPasswordViewModel
    {
        // Correo electrónico del usuario
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        // Token enviado al correo electrónico
        [Required(ErrorMessage = "El token de recuperación es obligatorio.")]
        public string Token { get; set; } = string.Empty;

        // Nueva contraseña
        [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [Display(Name = "Nueva contraseña")]
        public string Password { get; set; } = string.Empty;

        // Confirmación de contraseña
        [Required(ErrorMessage = "Debes confirmar tu contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
