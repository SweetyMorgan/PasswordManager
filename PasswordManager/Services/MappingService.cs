using PasswordManager.Extensions;
using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public class MappingService : IMappingService
    {
        private readonly string _filePath;
        public string FilePath => _filePath;
        private readonly ICryptoService _cryptoService;
        private readonly IFileStorageService _fileStorageService;
        public IFileStorageService FileStorageService => _fileStorageService;
        private readonly byte[] _key;
        private readonly int SaltSize = 16;
        private readonly object _mapLock = new();
        private Dictionary<string, string> _map = new();

        public MappingService(string filePath, ICryptoService cryptoService, IFileStorageService fileStorageService)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
            _key = LocalKeyStorage.GetOrCreateKey();
        }

        public async Task LoadAsync(byte[]? sessionKey)
        {
            if (sessionKey == null)
                throw new UnauthorizedAccessException("Доступ к маппингу запрещён — пользователь не авторизован.");

            if (!_fileStorageService.Exists(_filePath))
            {
                lock (_mapLock)
                {
                    _map = new Dictionary<string, string>();
                }
                await SaveAsync();
                return;
            }

            var encryptedFile = await ReadFileAsyncWithSaltCheck();

            byte[] salt = new byte[SaltSize];
            Array.Copy(encryptedFile, 0, salt, 0, SaltSize);
            byte[] encryptedData = new byte[encryptedFile.Length - SaltSize];
            Array.Copy(encryptedFile, SaltSize, encryptedData, 0, encryptedData.Length);

            byte[] derivedKey = DeriveKeyFromSalt(salt);

            byte[] decrypted;
            try
            {
                decrypted = _cryptoService.Decrypt(encryptedData, derivedKey);
            }
            catch (CryptographicException ex)
            {
                throw new UnauthorizedAccessException("Не удалось расшифровать маппинг-файл.", ex);
            }

            string json = Encoding.UTF8.GetString(decrypted);

            var newMap = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();

            Array.Clear(decrypted, 0, decrypted.Length);
            json.SecureClear();

            lock (_mapLock)
            {
                _map = newMap;
            }
        }

        public async Task SaveAsync()
        {
            Dictionary<string, string> mapCopy;
            lock (_mapLock)
            {
                mapCopy = new Dictionary<string, string>(_map);
            }

            string json = JsonSerializer.Serialize(mapCopy, new JsonSerializerOptions { WriteIndented = true });
            byte[] plainBytes = Encoding.UTF8.GetBytes(json);

            byte[] salt = await GetExistingSaltOrGenerateAsync();

            byte[] derivedKey = DeriveKeyFromSalt(salt);
            byte[] encrypted = _cryptoService.Encrypt(plainBytes, derivedKey);

            using var ms = new MemoryStream();
            ms.Write(salt, 0, salt.Length);
            ms.Write(encrypted, 0, encrypted.Length);

            await _fileStorageService.WriteAsync(_filePath, ms.ToArray());

            plainBytes.SecureClear();
            json.SecureClear();
        }

        public string GetPasswordHashId(string accountHashId)
        {
            lock (_mapLock)
            {
                return _map.TryGetValue(accountHashId, out var passwordHashId) ? passwordHashId : accountHashId;
            }
        }

        public void MapAccountToPassword(string accountHashId, string passwordHashId)
        {
            lock (_mapLock)
            {
                _map[accountHashId] = passwordHashId;
            }
        }

        public void RemoveAccountMapping(string accountHashId)
        {
            lock (_mapLock)
            {
                _map.Remove(accountHashId);
            }
        }

        public async Task<byte[]> GetSaltAsync()
        {
            if (!_fileStorageService.Exists(_filePath))
                throw new FileNotFoundException("Файл маппинга не найден.");

            var encryptedFile = await _fileStorageService.ReadAsync(_filePath);

            if (encryptedFile.Length < SaltSize)
                throw new InvalidDataException("Файл маппинга повреждён или слишком короткий.");

            byte[] salt = new byte[SaltSize];
            Array.Copy(encryptedFile, 0, salt, 0, SaltSize);
            return salt;
        }

        private async Task<byte[]> ReadFileAsyncWithSaltCheck()
        {
            if (!_fileStorageService.Exists(_filePath))
                throw new FileNotFoundException("Файл маппинга не найден.");

            var data = await _fileStorageService.ReadAsync(_filePath);

            if (data.Length < SaltSize)
                throw new InvalidDataException("Файл маппинга повреждён или слишком короткий.");

            return data;
        }

        private byte[] DeriveKeyFromSalt(byte[] salt) => _cryptoService.DeriveKey(_key, salt);

        private async Task<byte[]> GetExistingSaltOrGenerateAsync()
        {
            if (!_fileStorageService.Exists(_filePath))
                return RandomNumberGenerator.GetBytes(SaltSize);

            var data = await _fileStorageService.ReadAsync(_filePath);
            if (data.Length >= SaltSize)
            {
                byte[] salt = new byte[SaltSize];
                Array.Copy(data, 0, salt, 0, SaltSize);
                return salt;
            }
            else
            {
                return RandomNumberGenerator.GetBytes(SaltSize);
            }
        }
    }
}
