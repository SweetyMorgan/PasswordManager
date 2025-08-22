using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Notifiers;
using PasswordManager.Services;
using PasswordManager.ViewModels.Base;
using PasswordManager.ViewModels.Interfaces;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class ManagerVM : ViewModelBase, IWindowPositioner
    {
        private readonly IDialogService _dialogService;
        private readonly IVaultApplication _appVault;
        private readonly NotificationService _notificationService;
        public event EventHandler? ClearPasswordRequested;

        private bool _isAuthenticated;
        private string _loginError;
        private AccountsVM _accountsVM;
        public NotificationService NotificationService => _notificationService;
        private WindowPositionMode _windowPosition;
        public WindowPositionMode WindowPosition
        {
            get => _windowPosition;
            set => Set(ref _windowPosition, value);
        }

        public AccountsVM AccountsVM
        {
            get => _accountsVM;
            set => Set(ref _accountsVM, value);
        }

        public bool IsAuthenticated
        {
            get => _isAuthenticated;
            private set
            {
                if (Set(ref _isAuthenticated, value))
                {
                    OnPropertyChanged(nameof(IsLoginVisible));
                }
            }
        }

        public bool IsLoginVisible => !IsAuthenticated;
        public string LoginError
        {
            get => _loginError;
            set => Set(ref _loginError, value);
        }

        private string _welcomeMessage = @"Здравствуйте! Добро пожаловать в ЯПасс.
Сейчас вам нужно придумать и запомнить пароль!
Вот несколько условий для проверки надёжности пароля:
1. Обязательно наличие латинских букв. Например: 'abc'.
2. Длина пароля должна быть минимум 12 символов!
3. Обязательно наличие хотя бы одной цифры!
4. Обязательно наличие хотя бы одного символа '!@#$%^&*()-_=+[]{};:,.<>?'";
        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set => Set(ref _welcomeMessage, value);            
        }
        private bool _isFirstLogin;
        public bool IsFirstLogin
        {
            get => _isFirstLogin;
            set => Set(ref _isFirstLogin, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand HideToTrayCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public event Action HideToTray;

        public ManagerVM(IVaultApplication appVault, IDialogService dialogService, NotificationService notificationService)
            : base(notificationService)
        {
            IsAuthenticated = false;
            _dialogService = dialogService;
            _appVault = appVault;
            _notificationService = notificationService;
            Enum.TryParse(Properties.Settings.Default.WindowPositionMode, out _windowPosition);
            SettingsNotifier.WindowPositionChanged += OnWindowPositionChanged;
            _appVault.SessionClosed += (s, e) => _ = SessionClosedAsync(s, e);
            OnAccountsCreated();

            LoginCommand = new RelayCommand<object>(async param => await LoginAsync(param));
            HideToTrayCommand = new RelayCommand<object>(_ => HideToTray?.Invoke());
            OpenSettingsCommand = new RelayCommand<object>(_ => OpenSettings());
        }

        private async Task LoginAsync(object? parameter)
        {
            if (parameter is not PasswordBox passwordBox)
                return;

            SecureString securePassword = passwordBox.SecurePassword;

            var result = ValidatePassword(securePassword);
            Boolean.TryParse(result, out bool approved);
            if (approved)
            {
                try
                {
                    bool unlocked = await _appVault.UnlockSessionAsync(securePassword);

                    if (!unlocked)
                    {
                        await ShowErrorAsync(
                            "Ошибка входа: неверный пароль или повреждённый файл. \n" +
                            "Пожалуйста, попробуйте ввести пароль ещё раз или обратитесь в службу поддержки."
                        );
                        return;
                    }

                    var accounts = await _appVault.LoadAccountsAsync();
                    OnAccountsCreated();
                    AccountsVM = new AccountsVM(accounts, _appVault, securePassword, _dialogService, _notificationService);
                    ClearPasswordRequested?.Invoke(this, EventArgs.Empty);
                    IsAuthenticated = true;
                    LoginError = null;
                    await ShowInfoAsync("Вы успешно вошли в систему.");
                }
                catch (Exception)
                {
                    await ShowErrorAsync(
                        "Произошла ошибка при входе: возможно, пароль введён неверно либо база данных повреждена. \n" +
                        "Попробуйте снова или свяжитесь с поддержкой."
                        );
                }
            } 
            else
            {
                await ShowErrorAsync(
                    "Введёный вами пароль ненадёжен! \n" +
                    $"Причина отказа: {result}"
                    );
            }
        }

        private string ValidatePassword(SecureString password)
        {
            var plainPassword = SecureStringToString(password);
            if (string.IsNullOrWhiteSpace(plainPassword))
                return "Пароль не может быть пустым";
            if (plainPassword.Length < 12)
                return "Длина пароля должна быть минимум 12 символов";
            if (!Regex.IsMatch(plainPassword, @"[a-zA-Z]"))
                return "Пароль должен содержать латинские буквы";
            if (!Regex.IsMatch(plainPassword, @"\d"))
                return "Пароль должен содержать хотя бы одну цифру";
            if (!Regex.IsMatch(plainPassword, @"[!@#$%^&*()\-_=+\[\]{};:,.<>?]"))
                return "Пароль должен содержать хотя бы один специальный символ";
            ClearString(plainPassword);
            return "true";
        }
        private void OpenSettings()
        {
            _dialogService.OpenSettings(_appVault, _dialogService, _notificationService);
        }

        private void OnWindowPositionChanged(WindowPositionMode mode)
        {
            WindowPosition = mode;
        }

        private async Task SessionClosedAsync(object? sender, EventArgs e)
        {
            await ShowErrorAsync(@"Сессия завершена.");
            IsAuthenticated = false;
        }

        private void OnAccountsCreated()
        {
            IsFirstLogin = !_appVault.CheckAccounts();
        }

        private string SecureStringToString(SecureString ss)
        {
            IntPtr bstr = IntPtr.Zero;
            try
            {
                bstr = Marshal.SecureStringToBSTR(ss);
                return Marshal.PtrToStringBSTR(bstr);
            }
            finally
            {
                if (bstr != IntPtr.Zero)
                    Marshal.ZeroFreeBSTR(bstr);
            }
        }

        private unsafe void ClearString(string s)
        {
            fixed (char* ptr = s)
            {
                for (int i = 0; i < s.Length; i++)
                    ptr[i] = '\0';
            }
        }
    }
}
