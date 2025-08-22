using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public interface IDialogService
    {
        bool EditAccount(Account account, IVaultApplication appVault, NotificationService notificationService);
        bool ShowPassword(Account account, IVaultApplication appVault, NotificationService notificationService);
        bool OpenSettings(IVaultApplication appVault, IDialogService dialogService, NotificationService notificationService);
        Task<bool> ShowConfirmationAsync(string message, string title);
        string? SelectFolder(string? description = null);
    }

}
