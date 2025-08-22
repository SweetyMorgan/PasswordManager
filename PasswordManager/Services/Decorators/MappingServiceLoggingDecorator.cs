using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Decorators
{
    public class MappingServiceLoggingDecorator : IMappingService
    {
        private readonly IMappingService _inner;
        private readonly ILogger _logger;

        public string FilePath => _inner.FilePath;

        public IFileStorageService FileStorageService => _inner.FileStorageService;

        public MappingServiceLoggingDecorator(IMappingService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public string GetPasswordHashId(string accountHashId)
        {
            _logger.LogInfo($"Вызов GetPasswordHashId с accountHashId = {accountHashId}.");
            var result = _inner.GetPasswordHashId(accountHashId);
            _logger.LogInfo($"Результат GetPasswordHashId: {result}");
            return result;
        }

        public void MapAccountToPassword(string accountHashId, string passwordHashId)
        {
            _logger.LogInfo($"Вызов MapAccountToPassword с accountHashId = {accountHashId}, passwordHashId = {passwordHashId}.");
            _inner.MapAccountToPassword(accountHashId, passwordHashId);
            _logger.LogInfo("MapAccountToPassword выполнен.");
        }

        public void RemoveAccountMapping(string accountHashId)
        {
            _logger.LogInfo($"Вызов RemoveAccountMapping с accountHashId = {accountHashId}.");
            _inner.RemoveAccountMapping(accountHashId);
            _logger.LogInfo("RemoveAccountMapping выполнен.");
        }

        public async Task SaveAsync()
        {
            await _logger.ExecuteLoggedAsync(() => _inner.SaveAsync(), nameof(SaveAsync));
        }

        public async Task LoadAsync(byte[]? sessionKey)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.LoadAsync(sessionKey), nameof(LoadAsync));
        }

        public async Task<byte[]> GetSaltAsync()
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.GetSaltAsync(), nameof(GetSaltAsync));
        }
    }
}
