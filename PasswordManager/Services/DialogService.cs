using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using PasswordManager.ViewModels;
using PasswordManager.Views;
using System.Security;
using System.Windows;

namespace PasswordManager.Services
{

    public class DialogService : IDialogService
    {
        public bool EditAccount(Account account, IVaultApplication appVault, NotificationService notificationService)
        {
            var window = new EditAccountView
            {
                DataContext = new EditAccountVM(account, appVault, notificationService),
                Owner = System.Windows.Application.Current.MainWindow
            };
            return window.ShowDialog() == true;
        }

        public bool ShowPassword(Account account, IVaultApplication appVault, NotificationService notificationService)
        {
            var window = new ShowPasswordView
            {
                DataContext = new ShowPasswordVM(account, appVault, notificationService),
                Owner = System.Windows.Application.Current.MainWindow
            };
            return window.ShowDialog() == true;
        }

        public bool OpenSettings(IVaultApplication appVault, IDialogService dialogService, NotificationService notificationService)
        {
            var window = new SettingsView
            {
                DataContext = new SettingsVM(appVault, dialogService, notificationService),
                Owner = System.Windows.Application.Current.MainWindow
            };
            return window.ShowDialog() == true;
        }

        public Task<bool> ShowConfirmationAsync(string message, string title)
        {
            var result = System.Windows.MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

            return Task.FromResult(result == MessageBoxResult.Yes);
        }

        public string? SelectFolder(string? description = null)
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog();
            dialog.Description = description ?? "Выберите папку";
            dialog.ShowNewFolderButton = false;
            var result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
                return dialog.SelectedPath;
            else
                return null;
        }
    }

}