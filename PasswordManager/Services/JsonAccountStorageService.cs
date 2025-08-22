using PasswordManager.Extensions;
using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public class JsonAccountStorageService : IAccountStorageService
    {
        private readonly string _filePath;
        public string FilePath => _filePath;
        private readonly ICryptoService _cryptoService;
        private readonly IFileStorageService _fileStorageService;
        public IFileStorageService FileStorageService => _fileStorageService;
        private static readonly int SaltSize = 16;
        private static readonly Encoding Utf8 = Encoding.UTF8;

        private readonly SemaphoreSlim _fileLock = new(1, 1);

        public JsonAccountStorageService(string filePath, ICryptoService cryptoService, IFileStorageService fileStorageService)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
        }

        public bool Exists()
        {
            return _fileStorageService.Exists(FilePath);
        }

        public async Task<List<Account>> LoadAccountsAsync(byte[] key)
        {
            if (!_fileStorageService.Exists(_filePath))
                return new List<Account>();

            await _fileLock.WaitAsync();
            try
            {
                var fullData = await _fileStorageService.ReadAsync(_filePath);

                var (salt, cipher) = ExtractSaltAndCipher(fullData);

                try
                {
                    var decrypted = _cryptoService.Decrypt(cipher, key);
                    var accounts = JsonSerializer.Deserialize<List<Account>>(decrypted) ?? new List<Account>();

                    decrypted.SecureClear();

                    return accounts;
                }
                catch (CryptographicException ex)
                {
                    throw new UnauthorizedAccessException("Невозможно расшифровать файл. Возможно, пароль неверен.", ex);
                }
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<byte[]> LoadEncryptedBytesAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                if (!_fileStorageService.Exists(_filePath))
                    throw new FileNotFoundException($"File not found: {_filePath}");

                var data = await _fileStorageService.ReadAsync(_filePath);

                if (data.Length < SaltSize)
                    throw new InvalidDataException("File too short. No salt.");

                return data;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<byte[]> CreateEmptyVaultAsync(SecureString masterPassword)
        {
            var emptyAccounts = new List<Account>();
            return await EncryptAndSaveAsync(emptyAccounts, masterPassword);
        }

        public async Task SaveAccountsAsync(List<Account> accounts, byte[] key)
        {
            await _fileLock.WaitAsync();
            try
            {
                var fullData = _fileStorageService.Exists(_filePath)
                    ? await _fileStorageService.ReadAsync(_filePath)
                    : Array.Empty<byte>();

                var salt = fullData.Length >= SaltSize ? SubArray(fullData, 0, SaltSize) : RandomNumberGenerator.GetBytes(SaltSize);

                var json = JsonSerializer.Serialize(accounts);
                var plain = Utf8.GetBytes(json);

                var cipher = _cryptoService.Encrypt(plain, key);

                using var ms = new MemoryStream();
                ms.Write(salt, 0, salt.Length);
                ms.Write(cipher, 0, cipher.Length);

                await _fileStorageService.WriteAsync(_filePath, ms.ToArray());

                plain.SecureClear();
                json.SecureClear();
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword)
        {
            await _fileLock.WaitAsync();
            try
            {
                if (!_fileStorageService.Exists(_filePath))
                    throw new FileNotFoundException("Vault-файл не найден.");

                var fullData = await _fileStorageService.ReadAsync(_filePath);

                var (oldSalt, cipher) = ExtractSaltAndCipher(fullData);

                var oldKey = _cryptoService.DeriveKey(oldPassword, oldSalt);
                var decryptedBytes = _cryptoService.Decrypt(cipher, oldKey);

                var accounts = JsonSerializer.Deserialize<List<Account>>(decryptedBytes) ?? new List<Account>();

                decryptedBytes.SecureClear();
                oldKey.SecureClear();

                await EncryptAndSaveAsync(accounts, newPassword);
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private async Task<byte[]> EncryptAndSaveAsync(List<Account> accounts, SecureString password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var key = _cryptoService.DeriveKey(password, salt);

            var json = JsonSerializer.Serialize(accounts);
            var plain = Utf8.GetBytes(json);

            var encrypted = _cryptoService.Encrypt(plain, key);

            using var ms = new MemoryStream();
            ms.Write(salt, 0, salt.Length);
            ms.Write(encrypted, 0, encrypted.Length);

            var payload = ms.ToArray();

            await _fileStorageService.WriteAsync(_filePath, payload);

            plain.SecureClear();
            json.SecureClear();
            key.SecureClear();

            return payload;
        }

        public async Task<byte[]> GetSaltAsync()
        {
            if (!_fileStorageService.Exists(_filePath))
                throw new FileNotFoundException($"File not found: {_filePath}");

            var fullData = await _fileStorageService.ReadAsync(_filePath);

            if (fullData.Length < SaltSize)
                throw new InvalidDataException("File too short. No salt.");

            return SubArray(fullData, 0, SaltSize);
        }

        private static (byte[] salt, byte[] cipher) ExtractSaltAndCipher(byte[] data)
        {
            if (data.Length < SaltSize)
                throw new InvalidOperationException("File too short. No salt.");

            var salt = SubArray(data, 0, SaltSize);
            var cipher = SubArray(data, SaltSize, data.Length - SaltSize);

            return (salt, cipher);
        }

        private static byte[] SubArray(byte[] data, int index, int length)
        {
            var result = new byte[length];
            Array.Copy(data, index, result, 0, length);
            return result;
        }
    }
}
