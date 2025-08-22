using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services
{
    public class NamingService : INamingService
    {
        public string GetHashPath(string path)
        {
            var name = Path.GetFileName(path);
            var files = Directory.GetFiles(Path.GetDirectoryName(path));
            var hashName = "";
            foreach (var file in files)
            {
                var info = new FileInfo(file);
                var length = info.Length;
                if (info.Name == GetHashName(name + length))
                    hashName =  info.Name;
            }
            var hashPath = path.Replace(name, hashName);
            return hashPath;
        }

        public string SetHashPath(string path, long length)
        {
            var name = Path.GetFileName(path);
            var hashName = GetHashName(name + length);
            var newPath = path.Replace(name, hashName);
            return newPath;
        }

        private string GetHashName(string name)
        {
            using (var sHA256 = SHA256.Create())
            {
                byte[] nameBuffer = Encoding.UTF8.GetBytes(name);
                var hashName = sHA256.ComputeHash(nameBuffer);
                var sb = new StringBuilder();
                foreach (byte b in hashName)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
