using Hardcodet.Wpf.TaskbarNotification;
using Microsoft.Extensions.DependencyInjection;
using PasswordManager.ApplicationLayer;
using PasswordManager.ApplicationLayer.Decorators;
using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Extensions;
using PasswordManager.Models;
using PasswordManager.Services;
using PasswordManager.Services.Decorators;
using PasswordManager.Services.Interfaces;
using PasswordManager.ViewModels;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class App : System.Windows.Application
    {
        private readonly string AppFolderName = PasswordManager.Properties.Settings.Default.AppFolderName;
        private const string DataAccountFileName = "accounts.enc";
        private const string DataPasswordFileName = "passwords.enc";
        private const string DataMappingFileName = "mapping.enc";

        private ServiceProvider? _serviceProvider;
        private TaskbarIcon _notifyIcon;


        protected override void OnStartup(StartupEventArgs e)
        {

            base.OnStartup(e);

            if (PasswordManager.Properties.Settings.Default.CloudBackupFolder == null)
            {
                var backupFolder = "Backup";
                var backupPath = Path.Combine(AppFolderName, backupFolder);
                PasswordManager.Properties.Settings.Default.CloudBackupFolder = backupPath;
                PasswordManager.Properties.Settings.Default.Save();
            }

            var services = new ServiceCollection();
            var mainWindow = new MainWindow();
            services.AddSingleton<IWindowStateService>(new WindowStateService(mainWindow));
            ConfigureServices(services);

            _serviceProvider = services.BuildServiceProvider();

            var vm = _serviceProvider.GetRequiredService<ManagerVM>();
            mainWindow.DataContext = vm;
            Current.MainWindow = mainWindow;
            mainWindow.Show();

            var backupService = _serviceProvider.GetRequiredService<IBackupService>();

            var lastBackup = PasswordManager.Properties.Settings.Default.LastBackupDateTime;
            if ((DateTime.UtcNow - lastBackup).TotalDays >= 1)
            {
                backupService.BackupFiles();
            }

            var scheduler = new BackupScheduler(
                                executionTime: new TimeSpan(20, 0, 0),
                                backupAction: async () => await backupService.BackupFiles());

            _notifyIcon = (TaskbarIcon)FindResource("NotifyIcon");
        }

        private void ConfigureServices(IServiceCollection services)
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolderPath = Path.Combine(appDataPath, AppFolderName);
            Directory.CreateDirectory(appFolderPath);

            var logName = @"Logs/Log.txt";
            string accountPath = Path.Combine(appFolderPath, DataAccountFileName);
            string passwordPath = Path.Combine(appFolderPath, DataPasswordFileName);
            string mappingPath = Path.Combine(appFolderPath, DataMappingFileName);
            string logPath = Path.Combine(appFolderPath, logName);
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IBackupService, BackupService>();
            services.AddSingleton<NotificationService>(NotificationService.Instance);
            services.AddSingleton<ILogger>(sp => new Logger(logPath));
            services.AddSingleton<INamingService, NamingService>();
            services.AddDecoratedSingleton<IFileStorageService, FileStorageService, FileStorageLoggingDecorator>();
            services.AddDecoratedSingleton<ICryptoService, CryptoService, CryptoServiceLoggingDecorator>();
            services.AddDecoratedSingleton<IDialogService, DialogService, DialogServiceLoggingDecorator>();
            services.AddDecoratedSingleton<IPasswordStorageService, LazyPasswordStorageService, PasswordStorageLoggingDecorator>(sp =>
                new LazyPasswordStorageService(passwordPath,
                                               sp.GetRequiredService<ICryptoService>(),
                                               sp.GetRequiredService<IFileStorageService>()));
            services.AddDecoratedSingleton<IAccountStorageService, JsonAccountStorageService, AccountStorageLoggingDecorator>(sp =>
                new JsonAccountStorageService(accountPath,
                                              sp.GetRequiredService<ICryptoService>(),
                                              sp.GetRequiredService<IFileStorageService>()));
            services.AddDecoratedSingleton<IMappingService, MappingService, MappingServiceLoggingDecorator>(sp =>
                new MappingService(mappingPath,
                                   sp.GetRequiredService<ICryptoService>(),
                                   sp.GetRequiredService<IFileStorageService>()));

            services.AddDecoratedSingleton<IPasswordGenerator, PasswordGenerator, PasswordGeneratorLoggingDecorator>();
            services.AddDecoratedSingleton<IClipboardService, PasswordClipboardService, ClipboardLoggingDecorator>();
            services.AddDecoratedSingleton<ISession, AppSession, SessionLoggingDecorator>();

            services.AddDecoratedSingleton<IVaultApplication, VaultApplication, VaultApplicationLoggingDecorator>();

            services.AddSingleton<AccountsVM>();
            services.AddSingleton<ChangeMasterPasswordVM>();
            services.AddSingleton<EditAccountVM>();
            services.AddSingleton<ShowPasswordVM>();
            services.AddSingleton<SettingsVM>();
            services.AddSingleton<ManagerVM>();
            services.AddSingleton<MainWindow>(sp =>
            {
                var vm = sp.GetRequiredService<ManagerVM>();
                return new MainWindow { DataContext = vm };
            });
        }

        private void OpenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Current.MainWindow ?? _serviceProvider?.GetService<MainWindow>();
            if (mainWindow == null)
                return;

            if (!mainWindow.IsVisible)
                mainWindow.Show();

            mainWindow.WindowState = WindowState.Normal;
            mainWindow.Activate();
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            _notifyIcon?.Dispose();
            Shutdown();
        }

        private void NotifyIcon_TrayLeftMouseDown(object sender, RoutedEventArgs e)
        {
            OpenMenuItem_Click(sender, e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            ClipboardHost.Invoke(System.Windows.Clipboard.Clear);
            _serviceProvider?.GetRequiredService<IClipboardService>().Dispose();
            base.OnExit(e);
        }
    }
}
