using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IMappingService : IClearable
    {
        string GetPasswordHashId(string accountHashId);
        void MapAccountToPassword(string accountHashId, string passwordHashId);
        void RemoveAccountMapping(string accountHashId);
        Task SaveAsync();
        Task LoadAsync(byte[]? sessionKey);
        Task<byte[]> GetSaltAsync();
    }

}
