using System;
using System.Security.Cryptography;
using System.Text;

namespace RecruitmentManagementSystem.Helpers
{
    public static class SecurityHelper
    {
        private const string SaltPrefix = "RMS_SALT_2026::";

        public static string ComputePasswordHash(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
                return string.Empty;

            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(SaltPrefix + plainPassword);
                byte[] hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        public static bool VerifyPassword(string plainPassword, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string computed = ComputePasswordHash(plainPassword);
            return string.Equals(computed, storedHash.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
