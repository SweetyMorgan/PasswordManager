using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Notifiers;
using PasswordManager.Services;
using PasswordManager.ViewModels.Base;
using PasswordManager.ViewModels.Interfaces;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class AccountsVM : ViewModelBase, IWindowPositioner
    {
        private readonly IDialogService _dialogService;
        private readonly IVaultApplication _appVault;
        private readonly SecureString _securePassword;
        private readonly NotificationService _notificationService;
        public NotificationService NotificationService => _notificationService;
        private string _popupMessage;
        public string PopupMessage
        {
            get => _popupMessage;
            private set => Set(ref _popupMessage, value);
        }

        private WindowPositionMode _windowPosition;
        public WindowPositionMode WindowPosition
        {
            get => _windowPosition;
            set => Set(ref _windowPosition, value);
        }
        private int _passwordMemoryHoldSeconds;
        public int PasswordMemoryHoldSeconds
        {
            get => _passwordMemoryHoldSeconds;
            private set => Set(ref _passwordMemoryHoldSeconds, value);
        }
        public event Action ShowCopiedMessage;

        public ObservableCollection<Account> Accounts { get; }
        public Dictionary<Guid, Password> _passwords = new();

        private Account _selectedAccount;
        public Account SelectedAccount
        {
            get => _selectedAccount;
            set
            {
                if (Set(ref _selectedAccount, value))
                    OnPropertyChanged(nameof(IsEntrySelected));
            }
        }
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (Set(ref _searchText, value))
                    UpdateFilteredAccounts();
            }
        }

        private ObservableCollection<Account> _filteredAccounts = new();
        public ObservableCollection<Account> FilteredAccounts
        {
            get => _filteredAccounts;
            set => Set(ref _filteredAccounts, value);
        }

        public bool IsEntrySelected => SelectedAccount != null;
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand ShowCommand { get; }
        public ICommand LockSessionCommand { get; }
        public ICommand WindowStateChangedCommand { get; }

        public AccountsVM(List<Account> accounts, IVaultApplication appVault, SecureString securePassword, IDialogService dialogService, NotificationService notificationService)
            : base(notificationService)
        {
            Accounts = new ObservableCollection<Account>(accounts);
            _appVault = appVault;
            _dialogService = dialogService;
            _securePassword = securePassword;
            _notificationService = notificationService;
            Enum.TryParse(Properties.Settings.Default.WindowPositionMode, out _windowPosition);
            SettingsNotifier.WindowPositionChanged += OnWindowPositionChanged;
            _passwordMemoryHoldSeconds = Properties.Settings.Default.PasswordMemoryHoldSeconds;
            SettingsNotifier.PasswordMemoryHoldSecondsChanged += OnPasswordMemoryHoldSecondsChanged;

            AddCommand = new RelayCommand<object>(_ => AddAccount());
            EditCommand = new RelayCommand<Account>
                (
                    parameter =>
                    {
                        if (parameter is Account account)
                            EditAccount(account);
                    },
                    parameter => parameter is Account);
            DeleteCommand = new RelayCommand<Account>
                (
                    parameter =>
                    {
                        if (parameter is Account account)
                            DeleteAccount(account);
                    },
                    parameter => parameter is Account);

            _appVault.SessionClosed += SessionClosed;
            LockSessionCommand = new RelayCommand<object>(_ => LockSession());
            WindowStateChangedCommand = new RelayCommand<object>(_ => LockSession());
            CopyCommand = new RelayCommand<object>(_ => CopyPassword(), _ => SelectedAccount != null);
            ShowCommand = new RelayCommand<object>(_ => ShowPassword(), _ => SelectedAccount != null);
            FilteredAccounts = new ObservableCollection<Account>(Accounts);
            Accounts.CollectionChanged += (s, e) => UpdateFilteredAccounts();
            PopupMessage = $"Скопировано в буфер обмена!\nОчистка через {PasswordMemoryHoldSeconds / 60} минут.\nДля вставки нажмите комбинацию клавиш Ctrl+V.";
        }

        private async void AddAccount()
        {
            try
            {
                var newAcc = new Account();
                if (_dialogService.EditAccount(newAcc, _appVault, _notificationService))
                {
                    Accounts.Add(newAcc);
                    SelectedAccount = newAcc;
                    await SaveAccountsAsync();
                    await ShowInfoAsync("Аккаунт успешно добавлен.");
                }
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Не удалось добавить аккаунт. Попробуйте ещё раз или обратитесь в службу поддержки.");
            }
        }

        private async void EditAccount(Account account)
        {
            if (account == null)
            {
                await ShowErrorAsync("Выберите аккаунт для редактирования.");
                return;
            }

            try
            {
                if (_dialogService.EditAccount(account, _appVault, _notificationService))
                {
                    await ShowInfoAsync("Аккаунт успешно отредактирован.");
                    await SaveAccountsAsync(); 
                }
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Ошибка при редактировании аккаунта. Проверьте данные и попробуйте снова.");
            }
        }

        private async void DeleteAccount(Account account)
        {
            if (account == null)
            {
                await ShowErrorAsync("Выберите аккаунт для удаления.");
                return;
            }

            try
            {
                Accounts.Remove(account);
                await SaveAccountsAsync();
                await ShowInfoAsync("Аккаунт успешно удалён.");
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Не удалось удалить аккаунт. Попробуйте снова или обратитесь в поддержку.");
            }
        }

        private async void CopyPassword()
        {
            if (SelectedAccount == null)
            {
                await ShowErrorAsync("Выберите аккаунт для копирования пароля.");
                return;
            }

            try
            {
                var securePassword = await _appVault.GetPasswordAsync(SelectedAccount);
                if (securePassword == null || securePassword.Length == 0)
                {
                    await ShowErrorAsync(
                        "Пароль отсутствует. Убедитесь, что пароль введён для данного аккаунта.");
                    return;
                }

                await _appVault.CopyToClipboard(securePassword);
                ShowCopiedMessage?.Invoke();
            }
            catch (OperationCanceledException)
            {
                await ShowErrorAsync("Операция копирования была отменена пользователем.");
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Ошибка при копировании пароля. Попробуйте ещё раз или обратитесь в поддержку.");
            }
        }


        private void UpdateFilteredAccounts()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredAccounts = new ObservableCollection<Account>(Accounts);
                return;
            }

            var query = SearchText.Trim().ToLower();

            var byTitle = Accounts
                .Where(a => !string.IsNullOrEmpty(a.Title) && a.Title.ToLower().Contains(query));

            var byLogin = Accounts
                .Except(byTitle)
                .Where(a => !string.IsNullOrEmpty(a.Login) && a.Login.ToLower().Contains(query));

            var byUrl = Accounts
                .Except(byTitle.Concat(byLogin))
                .Where(a => !string.IsNullOrEmpty(a.Url) && a.Url.ToLower().Contains(query));

            var result = byTitle
                .Concat(byLogin)
                .Concat(byUrl)
                .ToList();

            FilteredAccounts = new ObservableCollection<Account>(result);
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


        private void ShowPassword()
        {
            if (SelectedAccount == null) return;

            _dialogService.ShowPassword(SelectedAccount, _appVault, _notificationService);
        }

        private async Task SaveAccountsAsync()
        {
            try
            {
                await _appVault.SaveAccountsAsync(Accounts.ToList());
            }
            catch (Exception)
            {
                await ShowErrorAsync(
                    "Ошибка при сохранении аккаунтов. Убедитесь, что база данных доступна, и попробуйте снова.");
            }
        }
        private void OnWindowPositionChanged(WindowPositionMode mode)
        {
            WindowPosition = mode;
        }

        private void OnPasswordMemoryHoldSecondsChanged(int  seconds)
        {
            PasswordMemoryHoldSeconds = seconds;
        }

        public void LockSession()
        {
            var minimized = _appVault.WindowMinimized();
            var dialogOpen = !_appVault.WindowDialogOpen();
            if (minimized && dialogOpen)
            {
                _appVault.LockSession();
            }
        }
        private void SessionClosed(object? sender, EventArgs e)
        {
            FilteredAccounts = new ObservableCollection<Account>();
        }
    }
}
