
using System;
using System.Text;
using System.Security.Cryptography;

namespace _3prmodule.Services
{
    public class Hash
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return BitConverter.ToString(
                    sha.ComputeHash(
                        Encoding.UTF8.GetBytes(password)
                    )
                ).Replace("-", "");
            }
        }
    }
}
