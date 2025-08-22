using System;
using PasswordManager.Models;
using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services.Decorators
{
    public class DialogServiceLoggingDecorator : IDialogService
    {
        private readonly IDialogService _inner;
        private readonly ILogger _logger;

        public DialogServiceLoggingDecorator(IDialogService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool EditAccount(Account account, IVaultApplication appVault, NotificationService notificationService)
        {
            _logger.LogInfo($"Вызов EditAccount");
            var result = _inner.EditAccount(account, appVault, notificationService);
            _logger.LogInfo($"EditAccount завершился.");
            return result;
        }

        public bool ShowPassword(Account account, IVaultApplication appVault, NotificationService notificationService)
        {
            _logger.LogInfo($"Вызов ShowPassword.");
            var result = _inner.ShowPassword(account, appVault, notificationService);
            _logger.LogInfo($"ShowPassword завершился.");
            return result;
        }

        public bool OpenSettings(IVaultApplication appVault, IDialogService dialogService, NotificationService notificationService)
        {
            _logger.LogInfo("Вызов OpenSettings.");
            var result = _inner.OpenSettings(appVault, dialogService, notificationService);
            _logger.LogInfo($"OpenSettings завершился.");
            return result;
        }

        public Task<bool> ShowConfirmationAsync(string message, string title)
        {
            _logger.LogInfo("Вызов ShowConfirmationAsync.");
            var result = _inner.ShowConfirmationAsync(message, title);
            _logger.LogInfo("ShowConfirmationAsync завершился");
            return result;
        }

        public string? SelectFolder(string? description = null)
        {
            _logger.LogInfo("Вызов SelectFolder.");
            var result = _inner.SelectFolder(description);
            _logger.LogInfo("SelectFolder завершился");
            return result;
        }
    }
}
