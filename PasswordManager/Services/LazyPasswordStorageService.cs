using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using PasswordManager.Models;
using PasswordManager.Extensions;

namespace PasswordManager.Services
{
    public class LazyPasswordStorageService : IPasswordStorageService
    {
        private readonly string _filePath;
        public string FilePath => _filePath;
        private readonly ICryptoService _cryptoService;
        private readonly IFileStorageService _fileStorageService;
        public IFileStorageService FileStorageService => _fileStorageService;

        private readonly int PasswordSaltSize = 16;

        private Dictionary<string, (long offset, int size)> _index = new();
        private byte[]? _passwordSalt;
        private readonly EncryptedPasswordDataFormatter _encryptedPasswordDataFormatter = new();
        private readonly object _indexLock = new();

        public LazyPasswordStorageService(string filePath, ICryptoService cryptoService, IFileStorageService fileStorageService)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
        }
        public void Dispose()
        {
            ClearIndex();
        }

        private async Task<byte[]> EnsurePasswordSaltAsync()
        {
            if (_passwordSalt != null)
                return _passwordSalt;

            if (_fileStorageService.Exists(_filePath))
            {
                var data = await _fileStorageService.ReadAsync(_filePath);
                if (data.Length < PasswordSaltSize)
                    throw new InvalidDataException("Файл паролей поврежден или слишком короткий.");

                _passwordSalt = new byte[PasswordSaltSize];
                Array.Copy(data, 0, _passwordSalt, 0, PasswordSaltSize);
            }
            else
            {
                _passwordSalt = RandomNumberGenerator.GetBytes(PasswordSaltSize);
            }
            return _passwordSalt;
        }

        private async Task<byte[]> LoadDecryptedBlockAsync(byte[] combinedSalt)
        {
            if (!_fileStorageService.Exists(_filePath))
                return Array.Empty<byte>();

            var fileData = await _fileStorageService.ReadAsync(_filePath);
            if (fileData.Length < PasswordSaltSize)
                throw new InvalidDataException("Файл паролей поврежден или слишком короткий.");

            _passwordSalt = new byte[PasswordSaltSize];
            Array.Copy(fileData, 0, _passwordSalt, 0, PasswordSaltSize);

            var encryptedBlock = new byte[fileData.Length - PasswordSaltSize];
            Array.Copy(fileData, PasswordSaltSize, encryptedBlock, 0, encryptedBlock.Length);

            var localKey = LocalKeyStorage.GetOrCreateKey();
            var derivedKey = _cryptoService.DeriveKey(localKey, combinedSalt);

            var decryptedBlock = _cryptoService.Decrypt(encryptedBlock, derivedKey);

            return decryptedBlock;
        }

        public async Task LoadIndexAsync(byte[]? sessionKey, byte[] combinedSalt)
        {
            if (sessionKey == null)
                return;

            var decryptedBlock = await LoadDecryptedBlockAsync(combinedSalt);

            if (decryptedBlock.Length == 0)
            {
                lock (_indexLock)
                    _index.Clear();

                _passwordSalt = null;
                return;
            }

            UpdateIndexFromBlock(decryptedBlock);
        }


        public async Task<SecureString> GetPasswordAsync(string hashId, byte[] sessionKey, byte[] combinedSalt)
        {
            if (sessionKey == null)
                return new SecureString();

            if (!TryGetIndexEntry(hashId, out var entry))
                return new SecureString();

            var decryptedBlock = await LoadDecryptedBlockAsync(combinedSalt);
            if (decryptedBlock.Length == 0)
                return new SecureString();

            if (entry.offset + entry.size > decryptedBlock.Length)
                throw new InvalidDataException("Индекс указывает за пределы данных.");

            var passwordBytesEncrypted = new byte[entry.size];
            Array.Copy(decryptedBlock, entry.offset, passwordBytesEncrypted, 0, entry.size);

            var encryptedStruct = DeserializeEncryptedPasswordData(passwordBytesEncrypted);

            var localKey = LocalKeyStorage.GetOrCreateKey();
            var derivedKey = _cryptoService.DeriveKey(localKey, combinedSalt);

            var passwordBytes = DecryptPasswordWithWrappedKey(encryptedStruct, derivedKey);

            var passwordStr = Encoding.UTF8.GetString(passwordBytes);
            var secure = ToSecureString(passwordStr);

            passwordBytes.SecureClear();
            passwordStr.SecureClear();

            return secure;
        }

        public async Task SaveOrUpdatePasswordAsync(string hashId, SecureString password, byte[] sessionKey, byte[] combinedSalt)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            var records = await LoadRecordsAsync(combinedSalt);

            var plainBytes = SecureStringToUtf8Bytes(password);
            try
            {
                var localKey = LocalKeyStorage.GetOrCreateKey();
                var derivedKey = _cryptoService.DeriveKey(localKey, combinedSalt);

                var encryptedPasswordData = EncryptPasswordWithWrappedKey(plainBytes, derivedKey);
                var encryptedBytesForFile = SerializeEncryptedPasswordData(encryptedPasswordData);

                var idx = records.FindIndex(r => r.hashId == hashId);
                if (idx >= 0)
                    records[idx] = (hashId, encryptedBytesForFile);
                else
                    records.Add((hashId, encryptedBytesForFile));

                var plainBlock = PasswordStorageBlock.Serialize(records);

                var encryptedBlock = _cryptoService.Encrypt(plainBlock, derivedKey);

                using var finalMs = new MemoryStream();
                finalMs.Write(_passwordSalt!, 0, _passwordSalt!.Length);
                finalMs.Write(encryptedBlock, 0, encryptedBlock.Length);

                await _fileStorageService.WriteAsync(_filePath, finalMs.ToArray());

                UpdateIndexFromBlock(plainBlock);
            }
            finally
            {
                plainBytes.SecureClear(); 
            }
        }
        private bool TryGetIndexEntry(string hashId, out (long offset, int size) entry)
        {
            lock (_indexLock)
            {
                return _index.TryGetValue(hashId, out entry);
            }
        }
        private async Task<List<(string hashId, byte[] data)>> LoadRecordsAsync(byte[] combinedSalt)
        {
            var decryptedBlock = await LoadDecryptedBlockAsync(combinedSalt);
            if (decryptedBlock.Length == 0)
            {
                _passwordSalt ??= await EnsurePasswordSaltAsync();
                return new List<(string, byte[])>();
            }

            return PasswordStorageBlock.ParseRecords(decryptedBlock);
        }

        private void UpdateIndexFromBlock(byte[] decryptedBlock)
        {
            var indexEntries = PasswordStorageBlock.ParseIndex(decryptedBlock);

            lock (_indexLock)
            {
                _index.Clear();

                foreach (var (hashId, offset, size) in indexEntries)
                {
                    _index[hashId] = (offset, size);
                }
            }
        }

        private void UpdateIndex(List<(string hashId, byte[] data)> records)
        {
            int recordCount = records.Count;
            int indexSize = 4 + 4 + recordCount * (32 + 8 + 4);

            _index.Clear();

            long offsetAcc = indexSize;

            foreach (var (hashId, data) in records)
            {
                _index[hashId] = (offsetAcc, data.Length);
                offsetAcc += data.Length;
            }
        }

        public async Task<byte[]> GetSaltAsync() => await EnsurePasswordSaltAsync();

        private static SecureString ToSecureString(string str)
        {
            var secureString = new SecureString();
            foreach (var c in str)
                secureString.AppendChar(c);
            secureString.MakeReadOnly();
            return secureString;
        }

        private static void ZeroizeString(ref string str)
        {
            unsafe
            {
                fixed (char* ptr = str)
                {
                    for (int i = 0; i < str.Length; i++)
                        ptr[i] = '\0';
                }
            }
            str = string.Empty;
        }

        private static byte[] SecureStringToUtf8Bytes(SecureString secureString)
        {
            if (secureString == null)
                throw new ArgumentNullException(nameof(secureString));

            IntPtr bstr = IntPtr.Zero;
            try
            {
                bstr = Marshal.SecureStringToGlobalAllocUnicode(secureString);

                int length = 0;
                while (Marshal.ReadInt16(bstr, length * 2) != 0)
                    length++;

                var chars = new char[length];
                Marshal.Copy(bstr, chars, 0, length);

                return Encoding.UTF8.GetBytes(chars);
            }
            finally
            {
                if (bstr != IntPtr.Zero)
                    Marshal.ZeroFreeGlobalAllocUnicode(bstr);
            }
        }



        private EncryptedPasswordData EncryptPasswordWithWrappedKey(byte[] plainPasswordBytes, byte[] derivedMasterKey)
        {
            var passwordKey = RandomNumberGenerator.GetBytes(32);

            var encryptedPasswordFull = _cryptoService.Encrypt(plainPasswordBytes, passwordKey);
            var encryptedPasswordKeyFull = _cryptoService.Encrypt(passwordKey, derivedMasterKey);

            passwordKey.SecureClear();

            var (pwdNonce, pwdTag, pwdCiphertext) = SplitEncryptedData(encryptedPasswordFull);
            var (keyNonce, keyTag, keyCiphertext) = SplitEncryptedData(encryptedPasswordKeyFull);

            return new EncryptedPasswordData
            {
                EncryptedPasswordKey = keyCiphertext,
                PasswordKeyNonce = keyNonce,
                PasswordKeyTag = keyTag,
                EncryptedPassword = pwdCiphertext,
                PasswordNonce = pwdNonce,
                PasswordTag = pwdTag
            };
        }

        private byte[] DecryptPasswordWithWrappedKey(EncryptedPasswordData data, byte[] derivedMasterKey)
        {
            var encryptedPasswordKeyFull = CombineEncryptedData(data.PasswordKeyNonce, data.PasswordKeyTag, data.EncryptedPasswordKey);
            var passwordKey = _cryptoService.Decrypt(encryptedPasswordKeyFull, derivedMasterKey);

            var encryptedPasswordFull = CombineEncryptedData(data.PasswordNonce, data.PasswordTag, data.EncryptedPassword);
            var passwordBytes = _cryptoService.Decrypt(encryptedPasswordFull, passwordKey);

            passwordKey.SecureClear();
            return passwordBytes;
        }

        private byte[] SerializeEncryptedPasswordData(EncryptedPasswordData data) =>
            _encryptedPasswordDataFormatter.Serialize(data);

        private EncryptedPasswordData DeserializeEncryptedPasswordData(byte[] bytes) =>
            _encryptedPasswordDataFormatter.Deserialize(bytes);

        private (byte[] nonce, byte[] tag, byte[] ciphertext) SplitEncryptedData(byte[] encryptedData) =>
            _encryptedPasswordDataFormatter.SplitEncryptedData(encryptedData);

        private byte[] CombineEncryptedData(byte[] nonce, byte[] tag, byte[] ciphertext) =>
            _encryptedPasswordDataFormatter.CombineEncryptedData(nonce, tag, ciphertext);

        public void ClearIndex()
        {
            lock (_indexLock)
                _index.Clear();
            _passwordSalt = null;
        }
    }
}
