using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PasswordManager.Services
{
    public static class LocalKeyStorage
    {
        private const string KeyFileName = "localkey.bin";

        public static byte[] GetOrCreateKey()
        {
            if (File.Exists(KeyFileName))
            {
                var protectedKey = File.ReadAllBytes(KeyFileName);
                return ProtectedData.Unprotect(protectedKey, null, DataProtectionScope.CurrentUser);
            }
            else
            {
                var key = RandomNumberGenerator.GetBytes(32);
                var protectedKey = ProtectedData.Protect(key, null, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(KeyFileName, protectedKey);
                return key;
            }
        }
    }

}
