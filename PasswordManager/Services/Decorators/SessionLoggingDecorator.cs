using System;
using System.Diagnostics.Eventing.Reader;
using System.Security;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services.Decorators
{
    public class SessionLoggingDecorator : ISession
    {
        private readonly ISession _inner;
        private readonly ILogger _logger;

        public SessionLoggingDecorator(ISession inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _inner.SessionExpired += () => _logger.LogInfo("Сессия истекла (SessionExpired событие).");
        }

        public bool IsUnlocked
        {
            get
            {
                _logger.LogInfo("Запрошено свойство IsUnlocked.");
                return _inner.IsUnlocked;
            }
        }

        public bool IsInitialized
        {
            get
            {
                _logger.LogInfo("Запрошено свойство IsInitialized.");
                return _inner.IsInitialized;
            }
        }

        public async Task<bool> TryUnlockAsync(SecureString password, byte[] vault)
        {
            return await _logger.ExecuteLoggedAsync(async () =>
            {
                var result = await _inner.TryUnlockAsync(password, vault);
                _logger.LogInfo($"Попытка открыть сессию завершилась: {(result ? "успешно" : "неуспешно")}.");
                return result;
            }, nameof(TryUnlockAsync));
        }

        public void Lock()
        {
            _logger.LogInfo("Вызван метод Lock.");
            _inner.Lock();
            _logger.LogInfo("Сессия заблокирована.");
        }

        public void Touch()
        {
            _logger.LogInfo("Вызван метод Touch.");
            _inner.Touch();
        }

        public byte[]? GetKey()
        {
            _logger.LogInfo("Вызван метод GetKey.");
            var key = _inner.GetKey();
            _logger.LogInfo($"Получен ключ: {(key == null ? "null" : $"[{key.Length} байт]")}.");
            return key;
        }

        public event Action SessionExpired
        {
            add { _inner.SessionExpired += value; }
            remove { _inner.SessionExpired -= value; }
        }
    }
}
