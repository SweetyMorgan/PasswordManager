using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Services;
using PasswordManager.ViewModels.Base;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Input;

public class ChangeMasterPasswordVM : ViewModelBase
{
    private readonly IVaultApplication _appVault;

    private string? _errorMessage;
    private bool _isChangeCompleted;

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => Set(ref _errorMessage, value);
    }

    public bool IsChangeCompleted
    {
        get => _isChangeCompleted;
        set => Set(ref _isChangeCompleted, value);
    }

    public event Action? PasswordChangeCompleted;

    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    public ChangeMasterPasswordVM(IVaultApplication appVault, NotificationService notificationService)
            : base(notificationService)
    {
        _appVault = appVault;

        ConfirmCommand = new RelayCommand<object>(async param =>
        {
            if (param is SecureString[] passwords && passwords.Length == 3)
            {
                await TryChangePasswordAsync(passwords[0], passwords[1], passwords[2]);
            }
        });
        CancelCommand = new RelayCommand<object>(_ =>
        {
            IsChangeCompleted = true;
            PasswordChangeCompleted?.Invoke();
        });
    }

    private async Task TryChangePasswordAsync(SecureString oldPassword, SecureString newPassword, SecureString confirmPassword)
    {
        ErrorMessage = null;

        if (IsNullOrEmpty(oldPassword)
            || IsNullOrEmpty(newPassword)
            || IsNullOrEmpty(confirmPassword))
        {
            ErrorMessage = "Пожалуйста, заполните все поля.";
            return;
        }

        if (!SecureStringEqual(newPassword, confirmPassword))
        {
            ErrorMessage = "Новый пароль и подтверждение не совпадают. Пожалуйста, введите одинаковые пароли.";
            return;
        }

        if (GetSecureStringLength(newPassword) < 8)
        {
            ErrorMessage = "Новый пароль должен быть не менее 8 символов. Попробуйте придумать более длинный и надёжный пароль.";
            return;
        }

        try
        {
            await _appVault.ChangeMasterPasswordAsync(oldPassword, newPassword);
            IsChangeCompleted = true;
            PasswordChangeCompleted?.Invoke();
            await ShowInfoAsync("Пароль успешно изменён.");
        }
        catch (Exception)
        {
            await ShowErrorAsync(
                "Ошибка при изменении пароля. Проверьте старый пароль и попробуйте снова или обратитесь в поддержку."
            );
        }
    }

    private bool IsNullOrEmpty(SecureString secure)
    {
        return secure == null || secure.Length == 0;
    }

    private bool SecureStringEqual(SecureString s1, SecureString s2)
    {
        IntPtr bstr1 = IntPtr.Zero;
        IntPtr bstr2 = IntPtr.Zero;

        try
        {
            bstr1 = Marshal.SecureStringToBSTR(s1);
            bstr2 = Marshal.SecureStringToBSTR(s2);

            string str1 = Marshal.PtrToStringBSTR(bstr1);
            string str2 = Marshal.PtrToStringBSTR(bstr2);

            return string.Equals(str1, str2);
        }
        finally
        {
            if (bstr1 != IntPtr.Zero) Marshal.ZeroFreeBSTR(bstr1);
            if (bstr2 != IntPtr.Zero) Marshal.ZeroFreeBSTR(bstr2);
        }
    }

    private int GetSecureStringLength(SecureString secure)
    {
        return secure?.Length ?? 0;
    }
}
