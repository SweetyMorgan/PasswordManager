using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Security;

namespace PasswordManager.Services
{
    public interface ICryptoService
    {
        byte[] DeriveKey(SecureString password, byte[] salt);
        byte[] DeriveKey(byte[] key, byte[] salt);
        byte[] Encrypt(byte[] data, byte[] key);
        byte[] Decrypt(byte[] encryptedData, byte[] key);
        bool VerifyKey(byte[] key, byte[] encryptedVault); // попытка расшифровать
    }
}
