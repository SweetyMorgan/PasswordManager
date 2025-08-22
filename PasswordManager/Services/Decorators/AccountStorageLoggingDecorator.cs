using System;
using System.Collections.Generic;
using System.Security;
using System.Threading.Tasks;
using PasswordManager.Models;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services.Decorators
{
    public class AccountStorageLoggingDecorator : IAccountStorageService
    {
        private readonly IAccountStorageService _inner;
        private readonly ILogger _logger;

        public string FilePath => _inner.FilePath;

        public IFileStorageService FileStorageService => _inner.FileStorageService;

        public AccountStorageLoggingDecorator(IAccountStorageService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<Account>> LoadAccountsAsync(byte[] key)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.LoadAccountsAsync(key), nameof(LoadAccountsAsync));
        }

        public async Task SaveAccountsAsync(List<Account> accounts, byte[] key)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.SaveAccountsAsync(accounts, key), nameof(SaveAccountsAsync));
        }

        public async Task<byte[]> LoadEncryptedBytesAsync()
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.LoadEncryptedBytesAsync(), nameof(LoadEncryptedBytesAsync));
        }

        public async Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.ChangeMasterPasswordAsync(oldPassword, newPassword), nameof(ChangeMasterPasswordAsync));
        }

        public async Task<byte[]> CreateEmptyVaultAsync(SecureString masterPassword)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.CreateEmptyVaultAsync(masterPassword), nameof(CreateEmptyVaultAsync));
        }

        public async Task<byte[]> GetSaltAsync()
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.GetSaltAsync(), nameof(GetSaltAsync));
        }

        public bool Exists()
        {
            return _inner.Exists();
        }
    }
}
