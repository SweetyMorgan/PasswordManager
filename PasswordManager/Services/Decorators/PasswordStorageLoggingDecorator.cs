using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Decorators
{
    public class PasswordStorageLoggingDecorator : IPasswordStorageService
    {
        private readonly IPasswordStorageService _inner;
        private readonly ILogger _logger;

        public string FilePath => _inner.FilePath;

        public IFileStorageService FileStorageService => _inner.FileStorageService;

        public PasswordStorageLoggingDecorator(IPasswordStorageService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task LoadIndexAsync(byte[]? key, byte[] combinedSalt)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.LoadIndexAsync(key, combinedSalt), nameof(LoadIndexAsync));
        }

        public async Task<SecureString> GetPasswordAsync(string hashId, byte[] sessionKey, byte[] combinedSalt)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.GetPasswordAsync(hashId, sessionKey, combinedSalt), nameof(GetPasswordAsync));
        }

        public async Task SaveOrUpdatePasswordAsync(string hashId, SecureString password, byte[] sessionKey, byte[] combinedSalt)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.SaveOrUpdatePasswordAsync(hashId, password, sessionKey, combinedSalt), nameof(SaveOrUpdatePasswordAsync));
        }

        public async Task<byte[]> GetSaltAsync()
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.GetSaltAsync(), nameof(GetSaltAsync));
        }
    }
}
