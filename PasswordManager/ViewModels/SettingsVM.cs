using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Notifiers;
using PasswordManager.Services;
using PasswordManager.ViewModels.Base;
using System.Windows.Input;

namespace PasswordManager.ViewModels
{
    public class SettingsVM : ViewModelBase
    {
        public event Action RequestClose;

        private readonly IVaultApplication _appVault;
        private readonly IDialogService _dialogService;
        private readonly NotificationService _notificationService;

        private bool _isMasterPasswordChanging;

        public bool IsMasterPasswordChanging
        {
            get => _isMasterPasswordChanging;
            private set
            {
                if (Set(ref _isMasterPasswordChanging, value))
                    OnPropertyChanged(nameof(IsSettingsMenuVisible));
            }
        }
        public bool IsSettingsMenuVisible => !IsMasterPasswordChanging;

        private ChangeMasterPasswordVM _changeMasterPasswordVM;
        public ChangeMasterPasswordVM ChangeMasterPasswordVM
        {
            get => _changeMasterPasswordVM;
            set => Set(ref _changeMasterPasswordVM, value);
        }
        private WindowPositionMode _windowPositionMode;
        public WindowPositionMode WindowPositionMode
        {
            get => _windowPositionMode;
            set
            {
                if (Set(ref _windowPositionMode, value))
                {
                    Properties.Settings.Default.WindowPositionMode = value.ToString();
                    Properties.Settings.Default.Save();

                    SettingsNotifier.Notify(value);
                }
            }
        }

        private int _sessionTimeoutSeconds;
        public int SessionTimeoutSeconds
        {
            get => _sessionTimeoutSeconds;
            set
            {
                int newValue = value;

                if (newValue > 30 * 60)
                    newValue = 30 * 60;
                else if (newValue < 1 * 60)
                    newValue = 1 * 60;

                if (Set(ref _sessionTimeoutSeconds, newValue))
                {
                    Properties.Settings.Default.SessionTimeoutSeconds = newValue;
                    Properties.Settings.Default.Save();

                    SettingsNotifier.NotifyTimeout(newValue);
                }
            }
        }

        private int _passwordMemoryHoldSeconds;
        public int PasswordMemoryHoldSeconds
        {
            get => _passwordMemoryHoldSeconds;
            set
            {
                int newValue = value;
                if (newValue < 60) 
                    newValue = 60;               
                else if (newValue > 1800) 
                    newValue = 1800;      

                if (Set(ref _passwordMemoryHoldSeconds, newValue))
                {
                    Properties.Settings.Default.PasswordMemoryHoldSeconds = newValue;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private int _cryptoIterationsCount;
        public int CryptoIterationsCount
        {
            get => _cryptoIterationsCount;
            set
            {
                int newValue = value;
                if (newValue < 10000) 
                    newValue = 10000;
                else if (newValue > 500_000) 
                    newValue = 500_000;

                if (Set(ref _cryptoIterationsCount, newValue))
                {
                    Properties.Settings.Default.CryptoIterationsCount = newValue;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private string _cloudBackupFolder;
        public string CloudBackupFolder
        {
            get => _cloudBackupFolder;
            set
            {
                if(Set(ref _cloudBackupFolder, value))
                {
                    Properties.Settings.Default.CloudBackupFolder = value;
                    Properties.Settings.Default.Save();
                }
            }
        }

        public ICommand ChangeMasterPasswordCommand { get; }
        public ICommand ClearVaultCommand {  get; }
        public ICommand SelectCloudFolderCommand { get; }

        public SettingsVM(IVaultApplication appVault, IDialogService dialogService, NotificationService notificationService)
            : base(notificationService)
        {
            _appVault = appVault;
            _notificationService = notificationService;
            _dialogService = dialogService;

            IsMasterPasswordChanging = false;
            ChangeMasterPasswordCommand = new RelayCommand<object>(_ => ChangeMasterPassword());
            ClearVaultCommand = new RelayCommand<object>(_ => ClearVault());
            SelectCloudFolderCommand = new RelayCommand<object>(_ => OnSelectCloudFolder());

            LoadSettings();
        }

        private void ChangeMasterPassword()
        {
            ChangeMasterPasswordVM = new ChangeMasterPasswordVM(_appVault, _notificationService);
            ChangeMasterPasswordVM.PasswordChangeCompleted += () =>
            {
                IsMasterPasswordChanging = false;
            };
            IsMasterPasswordChanging = true;
        }

        private void LoadSettings()
        {
            WindowPositionMode = Enum.TryParse(Properties.Settings.Default.WindowPositionMode, out WindowPositionMode mode) 
                ? mode : WindowPositionMode.BottomRight;

            SessionTimeoutSeconds = Properties.Settings.Default.SessionTimeoutSeconds;
            PasswordMemoryHoldSeconds = Properties.Settings.Default.PasswordMemoryHoldSeconds;

            CryptoIterationsCount = Properties.Settings.Default.CryptoIterationsCount;
            CloudBackupFolder = Properties.Settings.Default.CloudBackupFolder;
        }

        private async Task ClearVault()
        {
            var confirmed = await _dialogService.ShowConfirmationAsync(
                "Вы действительно хотите очистить хранилище?",
                "Да");
            if (confirmed)
            {
                RequestClose?.Invoke();
                await _appVault.ClearVault();
            }
        }

        private void OnSelectCloudFolder()
        {
            var selectedFolder = _dialogService.SelectFolder("Выберите папку облака");
            if (!string.IsNullOrWhiteSpace(selectedFolder))
                CloudBackupFolder = selectedFolder;
        }
    }
}
