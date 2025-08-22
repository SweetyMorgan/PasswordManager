using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public  class BackupScheduler
    {
        private readonly System.Threading.Timer _timer;
        private readonly TimeSpan _executionTime;  // Время запуска (например, 1:00)
        private readonly Func<Task> _backupAction;

        public BackupScheduler(TimeSpan executionTime, Func<Task> backupAction)
        {
            _executionTime = executionTime;
            _backupAction = backupAction ?? throw new ArgumentNullException(nameof(backupAction));

            var initialDelay = GetInitialDelay(_executionTime);
            _timer = new System.Threading.Timer(async _ => await TimerElapsed(), null, initialDelay, Timeout.InfiniteTimeSpan);
        }

        private TimeSpan GetInitialDelay(TimeSpan executionTime)
        {
            var now = DateTime.Now;
            var next = now.Date + executionTime;
            if (next <= now)
            {
                next = next.AddDays(1);
            }
            return next - now;
        }

        private async Task TimerElapsed()
        {
            try
            {
                await _backupAction();
            }
            catch (Exception ex)
            {
                // Логирование ошибки
            }
            finally
            {
                // Переустанавливаем таймер на 24 часа
                _timer.Change(TimeSpan.FromDays(1), Timeout.InfiniteTimeSpan);
            }
        }

        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
