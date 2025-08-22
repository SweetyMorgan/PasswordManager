using PasswordManager.Services.Interfaces;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace PasswordManager.Services
{
    public class PasswordGenerator : IPasswordGenerator
    {
        private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lower = "abcdefghijklmnopqrstuvwxyz";
        private const string Digits = "0123456789";
        private const string Special = "!@#$%^&*()-_=+[]{};:,.<>?";

        public int Length { get; set; } = 16;
        public bool UseUpper { get; set; } = true;
        public bool UseLower { get; set; } = true;
        public bool UseDigits { get; set; } = true;
        public bool UseSpecial { get; set; } = true;

        public string Generate()
        {
            var charSet = new StringBuilder();
            if (UseUpper) charSet.Append(Upper);
            if (UseLower) charSet.Append(Lower);
            if (UseDigits) charSet.Append(Digits);
            if (UseSpecial) charSet.Append(Special);

            if (charSet.Length == 0)
                throw new InvalidOperationException("Не выбран ни один тип символов!");

            var chars = charSet.ToString();
            var password = new char[Length];

            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                for (int i = 0; i < Length; i++)
                {
                    rng.GetBytes(bytes);
                    int idx = (int)(BitConverter.ToUInt32(bytes, 0) % chars.Length);
                    password[i] = chars[idx];
                }
            }
            return new string(password);
        }
    }
}
