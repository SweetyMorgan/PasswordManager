using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Models
{
    public class Account
    {
        public string HashId { get; set; }
        public string Title { get; set; }
        public string Login { get; set; }
        public string Url { get; set; }
        public string Note { get; set; }
        public string Salt { get; set; }

        public Account()
        {
            Salt = GenerateSalt();
            UpdateHashId();
        }

        public string ComputeHash()
        {
            string raw = Title + "|" + Login + "|" + Url + "|" + Salt;
            using var sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToBase64String(hashBytes);
        }

        public void UpdateHashId()
        {
            HashId = ComputeHash();
        }

        public static string GenerateSalt(int length = 16)
        {
            byte[] salt = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }
    }
}
