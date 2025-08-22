using PasswordManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IPasswordStorageService : IClearable
    {
        /// <summary>
        /// Загрузить данные паролей с файла
        /// </summary>
        Task LoadIndexAsync(byte[]? key, byte[] combidenSalt);

        /// <summary>
        /// Получить пароль для аккаунта по его метаданным
        /// </summary>
        Task<SecureString> GetPasswordAsync(string hashId, byte[] sessionKey, byte[] combinedSalt);

        /// <summary>
        /// Сохранить или обновить пароль для аккаунта
        /// </summary>
        Task SaveOrUpdatePasswordAsync(string hashId, SecureString password, byte[] sessionKey, byte[] combinedSalt);

        /// <summary>
        /// Получить соль файла паролей
        /// </summary>
        Task<byte[]> GetSaltAsync();
    }

}
