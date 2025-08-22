using PasswordManager.Extensions;
using PasswordManager.Notifiers;
using PasswordManager.Services.Interfaces;
using System;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public class AppSession : ISession, IDisposable
    {
        private readonly ICryptoService _cryptoService;
        private readonly object _syncLock = new();
        private CancellationTokenSource? _lockTimerCTS;

        private byte[]? _encryptionKey;
        private DateTime _lastActivity;

        private TimeSpan _inactivityTimeout = TimeSpan.FromSeconds(Properties.Settings.Default.SessionTimeoutSeconds);
        private static readonly int SaltSize = 16;
        private const int TimerDelayMs = 1000;

        public bool IsInitialized { get; private set; }

        public bool IsUnlocked
        {
            get
            {
                lock (_syncLock)
                {
                    return _encryptionKey != null;
                }
            }
        }

        public event Action? SessionExpired;

        public AppSession(ICryptoService cryptoService)
        {
            _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));
            SettingsNotifier.SessionTimeoutChanged += TimeoutChanged;
        }

        public async Task<bool> TryUnlockAsync(SecureString password, byte[] encryptedVaultFile)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (encryptedVaultFile == null || encryptedVaultFile.Length == 0) throw new ArgumentNullException(nameof(encryptedVaultFile));

            var salt = ExtractSalt(encryptedVaultFile);
            var key = _cryptoService.DeriveKey(password, salt);

            if (!_cryptoService.VerifyKey(key, StripSalt(encryptedVaultFile)))
            {
                key.SecureClear();
                return false;
            }

            lock (_syncLock)
            {
                _encryptionKey = key;
                _lastActivity = DateTime.UtcNow;
                IsInitialized = true;
            }

            StartAutoLockTimer();

            return true;
        }

        public void Touch()
        {
            lock (_syncLock)
            {
                if (_encryptionKey != null)
                    _lastActivity = DateTime.UtcNow;
            }
        }

        public void Lock()
        {
            lock (_syncLock)
            {
                if (_encryptionKey == null) return;

                _encryptionKey.SecureClear();
                _encryptionKey = null;

                _lockTimerCTS?.Cancel();
                _lockTimerCTS = null;
            }
        }

        private void StartAutoLockTimer()
        {
            lock (_syncLock)
            {
                _lockTimerCTS?.Cancel();
                _lockTimerCTS = new CancellationTokenSource();
                var token = _lockTimerCTS.Token;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        while (!token.IsCancellationRequested)
                        {
                            await Task.Delay(TimerDelayMs, token);
                            DateTime lastActivityCopy;
                            lock (_syncLock)
                            {
                                if (_encryptionKey == null)
                                    break;
                                lastActivityCopy = _lastActivity;
                            }

                            var idle = DateTime.UtcNow - lastActivityCopy;
                            if (idle > _inactivityTimeout)
                            {
                                Lock();
                                OnSessionExpired();
                                break;
                            }
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        
                    }
                }, token);
            }
        }

        protected virtual void OnSessionExpired()
        {
            SessionExpired?.Invoke();
        }

        public byte[]? GetKey()
        {
            lock (_syncLock)
            {
                return _encryptionKey != null ? (byte[])_encryptionKey.Clone() : null;
            }
        }

        private static byte[] ExtractSalt(byte[] encryptedVaultFile)
        {
            if (encryptedVaultFile.Length < SaltSize)
                throw new ArgumentException("Файл слишком мал для извлечения соли");

            var salt = new byte[SaltSize];
            Array.Copy(encryptedVaultFile, 0, salt, 0, SaltSize);
            return salt;
        }

        private static byte[] StripSalt(byte[] encryptedVaultFile)
        {
            if (encryptedVaultFile.Length < SaltSize)
                throw new ArgumentException("Файл слишком мал для удаления соли");

            var result = new byte[encryptedVaultFile.Length - SaltSize];
            Array.Copy(encryptedVaultFile, SaltSize, result, 0, result.Length);
            return result;
        }

        public void Dispose()
        {
            Lock();
            _lockTimerCTS?.Dispose();
        }

        private void TimeoutChanged(int seconds)
        {
            _inactivityTimeout = TimeSpan.FromSeconds(seconds);
        }
    }
}
