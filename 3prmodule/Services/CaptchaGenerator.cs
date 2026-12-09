
using System;
using System.Text;

namespace _3prmodule.Services
{
    public class CaptchaGenerator
    {
        private static Random random = new Random();

        public static string GenerateCaptchaText(int length)
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }

            return result.ToString();
        }
    }
}
