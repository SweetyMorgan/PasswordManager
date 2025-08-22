using PasswordManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.ApplicationLayer.Interfaces
{
    public interface IVaultApplication
    {
        event EventHandler? SessionClosed;
        Task ClearVault();
        Task<List<Account>> LoadAccountsAsync();
        Task<bool> UnlockSessionAsync(SecureString masterPassword);
        void LockSession();
        Task SaveAccountsAsync(List<Account> accounts);

        Task<SecureString?> GetPasswordAsync(Account account);
        Task SavePasswordAsync(Account account, SecureString password);

        SecureString GeneratePassword();
        Task CopyToClipboard(SecureString secureString);
        Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword);
        bool WindowMinimized();
        bool WindowDialogOpen();
        void OnSessionClosed();
        bool CheckAccounts();
    }

}
