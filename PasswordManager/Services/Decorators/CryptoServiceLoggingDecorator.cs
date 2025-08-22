using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System;
using System.Security;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

namespace PasswordManager.Services.Decorators
{
    public class CryptoServiceLoggingDecorator : ICryptoService
    {
        private readonly ICryptoService _inner;
        private readonly ILogger _logger;

        public CryptoServiceLoggingDecorator(ICryptoService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public byte[] DeriveKey(SecureString password, byte[] salt)
        {
            return _logger.ExecuteLogged(() => _inner.DeriveKey(password, salt), nameof(DeriveKey));
        }

        public byte[] DeriveKey(byte[] key, byte[] salt)
        {
            return _logger.ExecuteLogged(() => _inner.DeriveKey(key, salt), nameof(DeriveKey));
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            return _logger.ExecuteLogged(() => _inner.Encrypt(data, key), nameof(Encrypt));
        }

        public byte[] Decrypt(byte[] encryptedData, byte[] key)
        {
            return _logger.ExecuteLogged(() => _inner.Decrypt(encryptedData, key), nameof(Decrypt));
        }

        public bool VerifyKey(byte[] key, byte[] encryptedVault)
        {
            return _logger.ExecuteLogged(() => _inner.VerifyKey(key, encryptedVault), nameof(VerifyKey));
        }
    }
}
