using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface ISession
    {
        bool IsUnlocked { get; }
        bool IsInitialized { get; }
        Task<bool> TryUnlockAsync(SecureString password, byte[] vault);
        void Lock();
        void Touch();
        byte[]? GetKey();
        event Action SessionExpired;
    }
}
