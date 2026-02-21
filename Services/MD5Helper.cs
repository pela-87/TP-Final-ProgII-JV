using System.Security.Cryptography;
using System.Text;

namespace SitioUsuarios.Services
{
    public static class MD5Helper
    {
        public static string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return null;

            using (var md5 = MD5.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(texto);
                var hash = md5.ComputeHash(bytes);
                var builder = new StringBuilder();
                
                foreach (var b in hash)
                    builder.Append(b.ToString("x2"));
                
                return builder.ToString();
            }
        }
    }
}
