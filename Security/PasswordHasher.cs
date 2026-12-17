
using System;
using System.Security.Cryptography;

namespace InventoryTrackingSystem.Security
{
    public class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(
            string password, string storedPassword)
        {
            string[] parts = storedPassword.Split(':');

            if (parts.Length != 2)
                return false;

            byte[] salt;
            byte[] storedHash;

            try
            {
                salt = Convert.FromBase64String(parts[0]);
                storedHash = Convert.FromBase64String(parts[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (salt.Length != 16 || storedHash.Length != 32)
                return false;

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] newHash = pbkdf2.GetBytes(32);
                int difference = 0;

                for (int i = 0; i < storedHash.Length; i++)
                {
                    difference |= storedHash[i] ^ newHash[i];
                }

                return difference == 0;
            }
        }
    }
}
