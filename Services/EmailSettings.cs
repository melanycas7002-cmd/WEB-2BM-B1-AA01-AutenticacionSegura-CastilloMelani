
namespace AutenticacionSegura.Services
{
    public class EmailSettings
    {
        // Servidor SMTP del proveedor de correo
        public string Host { get; set; } = string.Empty;

        // Puerto de conexión SMTP
        public int Port { get; set; } = 587;

        // Usuario utilizado para autenticarse
        public string UserName { get; set; } = string.Empty;

        // Contraseña o clave de aplicación
        public string Password { get; set; } = string.Empty;

        // Dirección desde la que se enviarán los mensajes
        public string FromEmail { get; set; } = string.Empty;

        // Nombre que verá el destinatario
        public string FromName { get; set; } = string.Empty;
    }
}
