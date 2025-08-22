using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System.Security;

namespace PasswordManager.Services
{
    public interface IAccountStorageService : IClearable
    {
        Task<List<Account>> LoadAccountsAsync(byte[] key);
        Task SaveAccountsAsync(List<Account> accounts, byte[] key);
        Task<byte[]> LoadEncryptedBytesAsync();
        Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword);
        Task<byte[]> CreateEmptyVaultAsync(SecureString masterPassword);
        Task<byte[]> GetSaltAsync();
        bool Exists();
    }

}
