using System;
using System.IO;
using System.Security;
using System.Text;
using System.Security.Cryptography;
using PasswordManager.Services;

public class CryptoService : ICryptoService
{
    private const int KeySize = 32;    // 256-bit AES
    private const int NonceSize = 12;  // 96-bit GCM nonce
    private const int TagSize = 16;    // 128-bit GCM tag
    private const int SaltSize = 16;   // 128-bit PBKDF2 salt
    private readonly int Iterations = PasswordManager.Properties.Settings.Default.CryptoIterationsCount;

    public byte[] DeriveKey(SecureString password, byte[] salt)
    {
        var bstr = System.Runtime.InteropServices.Marshal.SecureStringToBSTR(password);
        try
        {
            var plain = System.Runtime.InteropServices.Marshal.PtrToStringBSTR(bstr) ?? string.Empty;
            using var kdf = new Rfc2898DeriveBytes(plain, salt, Iterations, HashAlgorithmName.SHA256);
            return kdf.GetBytes(KeySize);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.ZeroFreeBSTR(bstr);
        }
    }

    public byte[] DeriveKey(byte[] key, byte[] salt)
    {
        using var kdf = new Rfc2898DeriveBytes(key, salt, Iterations, HashAlgorithmName.SHA256);
        return kdf.GetBytes(KeySize);
    }

    public byte[] Encrypt(byte[] plainText, byte[] key)
    {
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var tag = new byte[TagSize];
        var cipher = new byte[plainText.Length];

        using var aes = new AesGcm(key);
        aes.Encrypt(nonce, plainText, cipher, tag);

        using var ms = new MemoryStream();
        ms.Write(nonce, 0, NonceSize);
        ms.Write(tag, 0, TagSize);
        ms.Write(cipher, 0, cipher.Length);
        return ms.ToArray();
    }

    public byte[] Decrypt(byte[] encryptedData, byte[] key)
    {
        if (encryptedData.Length < NonceSize + TagSize)
            throw new InvalidDataException("Encrypted data too short");

        var nonce = encryptedData.AsSpan(0, NonceSize).ToArray();
        var tag = encryptedData.AsSpan(NonceSize, TagSize).ToArray();
        var cipher = encryptedData.AsSpan(NonceSize + TagSize).ToArray();

        var plain = new byte[cipher.Length];

        using var aes = new AesGcm(key);
        aes.Decrypt(nonce, cipher, tag, plain);

        return plain;
    }

    public bool VerifyKey(byte[] key, byte[] encryptedData)
    {
        try
        {
            Decrypt(encryptedData, key);
            return true;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}