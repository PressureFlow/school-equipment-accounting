using System;
using System.Security.Cryptography;
using System.Text;

namespace WpfApp2.Security
{
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);

                foreach (byte item in bytes)
                {
                    builder.Append(item.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        public static bool Verify(string password, string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword))
                return false;

            string hash = Hash(password);

            return string.Equals(hash, storedPassword, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(password, storedPassword, StringComparison.Ordinal);
        }

        public static bool IsHash(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length != 64)
                return false;

            foreach (char item in value)
            {
                bool isDigit = item >= '0' && item <= '9';
                bool isLowerHex = item >= 'a' && item <= 'f';
                bool isUpperHex = item >= 'A' && item <= 'F';

                if (!isDigit && !isLowerHex && !isUpperHex)
                    return false;
            }

            return true;
        }
    }
}
