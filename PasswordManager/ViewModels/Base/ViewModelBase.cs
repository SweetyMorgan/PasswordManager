using PasswordManager.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.ViewModels.Base
{
    public abstract class ViewModelBase : INotifyPropertyChanged, IDisposable, IErrorDisplayable
    {
        private bool _disposed;
        protected NotificationService _notificationService;

        public ViewModelBase(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Уведомляет об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя свойства (автоматически подставляется компилятором).</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Универсальный метод для сеттера свойства с уведомлением.
        /// </summary>
        /// <typeparam name="T">Тип поля.</typeparam>
        /// <param name="field">Ссылка на поле.</param>
        /// <param name="value">Новое значение.</param>
        /// <param name="propertyName">Имя свойства (автоматически подставляется компилятором).</param>
        /// <returns>True, если значение изменилось.</returns>
        protected bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) 
        {
            if (!_disposed)
            {
                if (disposing)
                {

                }
                _disposed = true;
            }
        }

        public async Task ShowErrorAsync(string message)
        {
            await _notificationService.ShowErrorAsync(message);
        }

        public async Task ShowInfoAsync(string message)
        {
            await _notificationService.ShowInfoAsync(message);
        }
    }
}
