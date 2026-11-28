
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;

namespace AutenticacionSegura.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        // Enviar un correo electrónico real mediante SMTP
        public async Task EnviarCorreoAsync(
            string destinatario,
            string asunto,
            string mensaje)
        {
            // Comprobar que la configuración esté completa
            if (string.IsNullOrWhiteSpace(_settings.Host) ||
                string.IsNullOrWhiteSpace(_settings.UserName) ||
                string.IsNullOrWhiteSpace(_settings.Password) ||
                string.IsNullOrWhiteSpace(_settings.FromEmail))
            {
                throw new InvalidOperationException(
                    "La configuración del correo electrónico está incompleta."
                );
            }

            // Crear el mensaje
            var correo = new MimeMessage();

            correo.From.Add(
                new MailboxAddress(
                    _settings.FromName,
                    _settings.FromEmail
                )
            );

            correo.To.Add(
                MailboxAddress.Parse(destinatario)
            );

            correo.Subject = asunto;

            // Definir el contenido del mensaje
            correo.Body = new TextPart("plain")
            {
                Text = mensaje
            };

            // Conectarse al servidor SMTP y enviar el correo
            using var cliente = new SmtpClient();

            await cliente.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls
            );

            await cliente.AuthenticateAsync(
                _settings.UserName,
                _settings.Password
            );

            // MailKit 5: crear una solicitud de envío
            var solicitud = new SendRequest(correo);

            await cliente.SendAsync(solicitud);

            await cliente.DisconnectAsync(true);
        }
    }
}
