using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using REDABI.Utility;
using System;
using System.Threading.Tasks;
using REDABI.API.Controllers;

namespace REDABI.API.Controllers.Mail
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailController : BaseApiController
    {
        private readonly IEmailService _emailService;

        public MailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [Authorize(Roles = "Administrador,0")]
        [HttpGet]
        [Route("TestSend")]
        public async Task<IActionResult> TestSend()
        {
            try
            {
                var to = "jonperalv@gmail.com";
                var subject = "Prueba de correo REDABI";
                var body = "<p>Este es un correo de prueba enviado desde REDABI.</p>";

                await _emailService.EnviarCorreo(to, subject, body);

                return ResponseHelper.GetSuccessResponse(true, $"Correo de prueba enviado a {to}");
            }
            catch (Exception ex)
            {
                return ResponseHelper.GetErrorResponse(ex);
            }
        }
    }
}
