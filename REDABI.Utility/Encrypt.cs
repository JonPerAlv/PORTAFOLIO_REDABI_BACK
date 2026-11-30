using System.Security.Cryptography;
using System.Text;

namespace REDABI.Utility
{
    public class Encrypt
    {
        public static string GetSHA256(string str)
        {
            //SHA256 sha256 = SHA256Managed.Create();
            //ASCIIEncoding encoding = new ASCIIEncoding();
            //byte[] stream = null;
            //StringBuilder sb = new StringBuilder();
            //stream = sha256.ComputeHash(encoding.GetBytes(str));
            //for (int i = 0; i < stream.Length; i++) sb.AppendFormat("{0:x2}", stream[i]);
            //return sb.ToString();


            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(str));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
