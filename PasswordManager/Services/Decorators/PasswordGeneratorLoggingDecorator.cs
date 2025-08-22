using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services.Decorators
{
    public class PasswordGeneratorLoggingDecorator : IPasswordGenerator
    {
        private readonly IPasswordGenerator _inner;
        private readonly ILogger _logger;

        public PasswordGeneratorLoggingDecorator(IPasswordGenerator inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public string Generate()
        {
            _logger.LogInfo("Вызов метода Generate пароля.");
            var password = _inner.Generate();
            _logger.LogInfo("Сгенерирован пароль.");
            return password;
        }
    }
}
