using System.Threading.Tasks;

namespace REDABI.Utility
{
    public interface IEmailService
    {
        Task EnviarCorreo(string toEmail, string subject, string body);
    }
}
