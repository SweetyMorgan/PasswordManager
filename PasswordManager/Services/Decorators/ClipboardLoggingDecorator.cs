using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Decorators
{
    public class ClipboardLoggingDecorator : IClipboardService
    {
        private readonly IClipboardService _inner;
        private readonly ILogger _logger;

        public ClipboardLoggingDecorator(IClipboardService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task CopyAsync(SecureString password)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.CopyAsync(password), nameof(CopyAsync));
        }

        public void Dispose()
        {
            _logger.LogInfo("Вызван метод Dispose у ClipboardService.");
            _inner.Dispose();
            _logger.LogInfo("Dispose завершён.");
        }
    }
}
