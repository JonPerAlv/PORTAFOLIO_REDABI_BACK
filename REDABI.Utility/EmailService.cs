using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Collections.Generic;

namespace REDABI.Utility
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Envía un correo de forma asíncrona sin bloquear el hilo principal.
        /// Fire-and-forget: La operación se ejecuta en segundo plano.
        /// </summary>
        public async Task EnviarCorreo(string toEmail, string subject, string body)
        {
            // Ejecutar en segundo plano SIN esperar (fire-and-forget real)
            _ = Task.Run(async () => {
                try
                {
                    var smtpHost = _configuration["Smtp:Host"];
                    var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
                    var smtpUser = _configuration["Smtp:Usuario"];
                    var smtpPass = _configuration["Smtp:Password"];
                    var enableSsl = bool.Parse(_configuration["Smtp:EnableSsl"] ?? "true");
                    var fromEmail = _configuration["Smtp:FromEmail"];
                    var fromName = _configuration["Smtp:FromName"] ?? "RED MAIZ";

                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress(fromName, fromEmail));
                    message.To.Add(MailboxAddress.Parse(toEmail));
                    message.Subject = subject;

                    var bodyBuilder = new BodyBuilder { HtmlBody = body };
                    message.Body = bodyBuilder.ToMessageBody();

                    using (var client = new MailKit.Net.Smtp.SmtpClient())
                    {
                        // Timeout de 10 segundos para evitar bloqueos prolongados
                        client.Timeout = 10000;
                        
                        // Optimización: Bypass de validación de certificados si es necesario (común en servidores internos)
                        client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                        SecureSocketOptions socketOptions = SecureSocketOptions.StartTls;
                        if (smtpPort == 465) socketOptions = SecureSocketOptions.SslOnConnect;
                        else if (!enableSsl) socketOptions = SecureSocketOptions.None;

                        await client.ConnectAsync(smtpHost, smtpPort, socketOptions);

                        if (!string.IsNullOrEmpty(smtpUser))
                        {
                            await client.AuthenticateAsync(smtpUser, smtpPass);
                        }

                        await client.SendAsync(message);
                        await client.DisconnectAsync(true);
                    }
                    Console.WriteLine($"[EmailService] ✓ Correo enviado exitosamente a {toEmail}");
                }
                catch (Exception ex)
                {
                    // Loguear error sin bloquear el flujo principal
                    Console.WriteLine($"[EmailService] ✗ ERROR al enviar correo a {toEmail}: {ex.Message}");
                }
            });
            
            // Retornamos inmediatamente sin esperar el envío SMTP
            await Task.CompletedTask;
        }
    }
}
