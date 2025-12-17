using System;
using System.Security.Cryptography;
using System.Text;

namespace SalarioPlus.Services
{
    public class PasswordService
    {
        // Hash SHA256 simple (mejor que texto plano). Luego puedes subir a BCrypt.
        public string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes); // 64 chars HEX
        }

        public bool Verify(string input, string hash)
        {
            if (string.IsNullOrWhiteSpace(hash)) return false;
            return Hash(input).Equals(hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
