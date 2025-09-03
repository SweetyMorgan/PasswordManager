using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Services;
using PasswordManager.Models;
using PasswordManager.ViewModels.Base;
using System.Security;
using System.Windows.Input;
using System.Dynamic;

namespace PasswordManager.ViewModels
{
    public class EditAccountVM : ViewModelBase
    {
        private readonly IVaultApplication _appVault;
        private readonly Account _account;
        private readonly NotificationService _notificationService;

        private SecureString _password;
        public SecureString Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        public event Action<SecureString>? PasswordGenerated;
        public event Action<bool?> RequestClose;

        private string _title;
        public string Title
        {
            get => _title;
            set => Set(ref _title, value);
        }

        private string _login;
        public string Login
        {
            get => _login;
            set => Set(ref _login, value);
        }

        private string _url;
        public string Url
        {
            get => _url;
            set => Set(ref _url, value);
        }

        private string _note;
        public string Note
        {
            get => _note;
            set => Set(ref _note, value);
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GeneratePasswordCommand { get; }

        public EditAccountVM(Account account, IVaultApplication appVault, NotificationService notificationService, SecureString? password = null)
            : base(notificationService)
        {
            _appVault = appVault;
            _account = account;
            Password = password;
            _notificationService = notificationService;

            Title = _account.Title;
            Login = _account.Login;
            Url = _account.Url;
            Note = _account.Note;

            OkCommand = new RelayCommand<object>(async _ => await OnOk());
            CancelCommand = new RelayCommand<object>(_ => OnCancel());
            GeneratePasswordCommand = new RelayCommand<object>(_ => OnGeneratePassword());

            if (account.Title != null)
            {
                GetPassword(account);
            }

        }

        private void SaveAccount()
        {
            _account.Title = Title;
            _account.Login = Login;
            _account.Url = Url;
            _account.Note = Note;
        }

        private async Task OnOk()
        {
            SaveAccount();

            if (Password == null || Password.Length == 0)
            {
                await ShowErrorAsync(
                    "Пароль не задан. Пожалуйста, введите пароль для аккаунта или сгенерируйте новый."
                );
                return;
            }

            try
            {
                await _appVault.SavePasswordAsync(_account, Password);
                RequestClose?.Invoke(true);
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Не удалось сохранить пароль. Попробуйте снова или обратитесь в службу поддержки."
                );
            }
        }

        private void OnCancel() => RequestClose?.Invoke(false);

        private void OnGeneratePassword()
        {
            var generator = new PasswordGenerator
            {
                Length = 16,
                UseUpper = true,
                UseLower = true,
                UseDigits = true,
                UseSpecial = false
            };

            string generated = generator.Generate();

            Password?.Dispose();
            Password = ConvertToSecureString(generated);

            PasswordGenerated?.Invoke(Password);

            ClearString(generated);
        }

        private SecureString ConvertToSecureString(string str)
        {
            var secure = new SecureString();
            foreach (char c in str)
            {
                secure.AppendChar(c);
            }
            secure.MakeReadOnly();
            return secure;
        }

        private unsafe void ClearString(string str)
        {
            fixed (char* ptr = str)
            {
                for (int i = 0; i < str.Length; i++)
                {
                    ptr[i] = '\0';
                }
            }
        }

        public void SetPassword(SecureString securePassword)
        {
            Password?.Dispose();
            Password = securePassword.Copy();
        }

        private async void GetPassword(Account account)
        {
            Password = await _appVault.GetPasswordAsync(account);
            PasswordGenerated?.Invoke(Password);
        }
    }
}
