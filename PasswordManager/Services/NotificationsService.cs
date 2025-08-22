using PasswordManager.Models;
using System.Collections.ObjectModel;

namespace PasswordManager.Services
{
    public class NotificationService
    {
        public ObservableCollection<NotificationMessage> Messages { get; } = new();

        private static NotificationService _instance;
        public static NotificationService Instance => _instance ??= new NotificationService();

        private NotificationService() { }

        /// <summary>
        /// Показывает сообщение об ошибке, автоматически скрывает через время
        /// </summary>
        public async Task ShowErrorAsync(string message, int durationMs = 5000)
        {
            var notification = new NotificationMessage
            {
                Text = message,
                IsError = true
            };

            Messages.Add(notification);

            notification.IsVisible = true;

            await Task.Delay(durationMs);

            notification.IsVisible = false;

            await Task.Delay(300);

            Messages.Remove(notification);
        }

        public async Task ShowInfoAsync(string message, int durationMs = 3000)
        {
            var notification = new NotificationMessage
            {
                Text = message,
                IsError = false
            };

            Messages.Add(notification);
            notification.IsVisible = true;

            await Task.Delay(durationMs);

            notification.IsVisible = false;
            await Task.Delay(300);

            Messages.Remove(notification);
        }

    }
}
