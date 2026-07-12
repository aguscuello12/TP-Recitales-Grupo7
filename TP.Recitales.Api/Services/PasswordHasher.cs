using System.Security.Cryptography;

namespace TP.Recitales.Api.Services
{
    public static class PasswordHasher
    {
        // Genera un salt aleatorio único
        public static string GenerateSalt()
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(saltBytes);
        }

        // Combina la contraseña con el salt y genera el hash
        public static string HashPassword(string password, string salt)
        {
            using var sha256 = SHA256.Create();
            var combined = password + salt;
            var bytes = System.Text.Encoding.UTF8.GetBytes(combined);
            var hashBytes = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }

        // Verifica si una contraseña ingresada coincide con el hash guardado
        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            var hashToCheck = HashPassword(password, salt);
            return hashToCheck == storedHash;
        }
    }
}