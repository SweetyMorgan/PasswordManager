using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Services;
using PasswordManager.ViewModels.Base;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class ShowPasswordVM : ViewModelBase
    {
        private readonly IVaultApplication _appVault;
        private SecureString _securePassword;
        private CancellationTokenSource _autoHideTokenSource;
        private readonly Account _account;
        private readonly NotificationService _notificationService;

        public string Title { get; }
        public string Username { get; }
        public string Url { get; }
        public Action<string> InjectPasswordToUI { get; set; }
        public Action ClearPasswordFromUI { get; set; }

        private CancellationTokenSource _cts;

        private bool _isPasswordVisible;
        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            private set
            {
                if (Set(ref _isPasswordVisible, value))
                    OnPropertyChanged(nameof(PasswordEyeIcon));
            }
        }

        private int _secondsRemaining;
        public int SecondsRemaining
        {
            get => _secondsRemaining;
            private set => Set(ref _secondsRemaining, value);
        }

        public string CountdownMessage =>
            $"Пароль автоматически скроется через: {SecondsRemaining} сек.";

        public string PasswordEyeIcon => IsPasswordVisible ? "🙈" : "👁";

        public ICommand CopyCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; }

        public event Action<bool?> RequestClose;
        public event Action ShowCopiedMessage;

        public ShowPasswordVM(Account account, IVaultApplication appVault, NotificationService notificationService)
            : base(notificationService)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));
            _account = account;

            Title = account.Title;
            Username = account.Login;
            Url = account.Url;

            _appVault = appVault ?? throw new ArgumentNullException(nameof(appVault));
            _notificationService = notificationService;

            CopyCommand = new RelayCommand<object>(_ => CopyPassword(), _ => IsPasswordVisible);
            CancelCommand = new RelayCommand<object>(_ => RequestClose?.Invoke(false));
            TogglePasswordVisibilityCommand = new RelayCommand<object>(async _ => await TogglePasswordVisibilityAsync());
        }

        private async Task TogglePasswordVisibilityAsync()
        {
            if (!IsPasswordVisible)
            {
                try
                {
                    _securePassword = await _appVault.GetPasswordAsync(_account);
                    if (_securePassword == null || _securePassword.Length == 0)
                    {
                        await ShowErrorAsync("Пароль отсутствует. Пожалуйста, убедитесь, что пароль для данного аккаунта установлен.");
                        return;
                    }

                    var plain = SecureStringToPlain(_securePassword);

                    InjectPasswordToUI?.Invoke(plain);
                    ClearString(plain);

                    IsPasswordVisible = true;
                    _cts?.Cancel();
                    _cts = new CancellationTokenSource();
                    _ = AutoHidePasswordAsync(_cts.Token);
                }
                catch (Exception)
                {
                    await ShowErrorAsync("Не удалось получить пароль. Попробуйте снова или обратитесь в поддержку.");
                }
            }
            else
            {
                HidePassword();
            }
        }

        private async Task AutoHidePasswordAsync(CancellationToken token)
        {
            try
            {
                for (int i = 10; i > 0; i--)
                {
                    SetSecondsRemaining(i);
                    await Task.Delay(1000, token);

                    if (token.IsCancellationRequested)
                        return;
                }

                if (!token.IsCancellationRequested)
                    HidePassword();
            }
            catch (TaskCanceledException)
            {

            }
            finally
            {
                SetSecondsRemaining(0);
            }
        }

        private void SetSecondsRemaining(int value)
        {
            if (Set(ref _secondsRemaining, value))
                OnPropertyChanged(nameof(CountdownMessage));
        }

        private void HidePassword()
        {
            ClearPasswordFromUI?.Invoke();
            IsPasswordVisible = false;
            _cts?.Cancel();
        }

        private async void CopyPassword()
        {
            if (_securePassword == null || _securePassword.Length == 0)
            {
                await ShowErrorAsync("Пароль отсутствует для копирования.");
                return;
            }

            try
            {
                await _appVault.CopyToClipboard(_securePassword);

                ShowCopiedMessage?.Invoke();
                await ShowInfoAsync("Пароль скопирован в буфер обмена.");
            }
            catch (OperationCanceledException)
            {
                await ShowErrorAsync("Операция копирования была отменена пользователем.");
            }
            catch (Exception)
            {
                await ShowErrorAsync("Ошибка при копировании пароля. Попробуйте ещё раз или обратитесь в поддержку.");
            }
        }

        private string SecureStringToPlain(SecureString ss)
        {
            var ptr = Marshal.SecureStringToBSTR(ss);
            try { return Marshal.PtrToStringBSTR(ptr); }
            finally { Marshal.ZeroFreeBSTR(ptr); }
        }
        private unsafe void ClearString(string s)
        {
            fixed (char* p = s)
                for (int i = 0; i < s.Length; i++)
                    p[i] = '\0';
        }
    }
}
