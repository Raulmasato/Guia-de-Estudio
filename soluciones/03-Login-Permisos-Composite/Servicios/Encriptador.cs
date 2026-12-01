using System.Security.Cryptography;
using System.Text;

namespace Servicios
{
    /// <summary>
    /// Nunca se guarda la contraseña en texto plano: se guarda su hash.
    /// Al loguear se hashea lo que escribió el usuario y se comparan hashes.
    /// </summary>
    public static class Encriptador
    {
        public static string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
