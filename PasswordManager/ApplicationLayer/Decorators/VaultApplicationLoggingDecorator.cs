using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;
using System.Threading.Tasks;

namespace PasswordManager.ApplicationLayer.Decorators
{

    public class VaultApplicationLoggingDecorator : IVaultApplication
    {
        private readonly IVaultApplication _inner;
        private readonly ILogger _logger;
        public async Task ClearVault()
        {
            await _logger.ExecuteLoggedAsync(() => _inner.ClearVault(), nameof(ClearVault));
        }
        public VaultApplicationLoggingDecorator(IVaultApplication inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public event EventHandler? SessionClosed
        {
            add => _inner.SessionClosed += value;
            remove => _inner.SessionClosed -= value;
        }
        public bool CheckAccounts()
        {
            return _inner.CheckAccounts();
        }

        public async Task<List<Account>> LoadAccountsAsync()
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.LoadAccountsAsync(), nameof(LoadAccountsAsync));
        }

        public async Task<bool> UnlockSessionAsync(SecureString masterPassword)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.UnlockSessionAsync(masterPassword), nameof(UnlockSessionAsync));
        }

        public void LockSession()
        {
            _logger.LogInfo("Вызван метод LockSession.");
            _inner.LockSession();
            _logger.LogInfo("Сессия заблокирована.");
        }

        public async Task SaveAccountsAsync(List<Account> accounts)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.SaveAccountsAsync(accounts), nameof(SaveAccountsAsync));
        }

        public async Task<SecureString?> GetPasswordAsync(Account account)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.GetPasswordAsync(account), nameof(GetPasswordAsync));
        }

        public async Task SavePasswordAsync(Account account, SecureString password)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.SavePasswordAsync(account, password), nameof(SavePasswordAsync));
        }

        public SecureString GeneratePassword()
        {
            _logger.LogInfo("Вызван метод GeneratePassword.");
            var password = _inner.GeneratePassword();
            _logger.LogInfo("Пароль сгенерирован.");
            return password;
        }

        public async Task CopyToClipboard(SecureString secureString)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.CopyToClipboard(secureString), nameof(CopyToClipboard));
        }

        public async Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.ChangeMasterPasswordAsync(oldPassword, newPassword), nameof(ChangeMasterPasswordAsync));
        }

        public bool WindowMinimized()
        {
            return _logger.ExecuteLogged(() => _inner.WindowMinimized(), nameof(WindowMinimized));
        }

        public bool WindowDialogOpen()
        {
            return _logger.ExecuteLogged(() => _inner.WindowDialogOpen(), nameof(WindowDialogOpen));
        }

        public void OnSessionClosed()
        {
            _logger.LogInfo("Вызван метод OnSessionClosed.");
            _inner.OnSessionClosed();
            _logger.LogInfo("Метод OnSessionClosed обработан.");
        }
    }
}
