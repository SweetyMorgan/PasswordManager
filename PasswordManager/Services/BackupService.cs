using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services
{
    public class BackupService : IBackupService
    {
        private readonly string _localBackupFolder;
        private readonly string _cloudBackupFolder;
        private readonly IFileStorageService _fileStorageService;

        private DateTime _lastBackupDateTime;

        public BackupService(IFileStorageService fileStorageService)
        {
            _localBackupFolder = GetLocalBackupFolder();
            _cloudBackupFolder = Properties.Settings.Default.CloudBackupFolder;
            _lastBackupDateTime = Properties.Settings.Default.LastBackupDateTime;

            _fileStorageService = fileStorageService;
        }

        private string GetLocalBackupFolder()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolderName = Properties.Settings.Default.AppFolderName ?? "PasswordManager";
            var appFolderPath = Path.Combine(appDataPath, appFolderName);
            Directory.CreateDirectory(appFolderPath);
            return appFolderPath;
        }

        public async Task BackupFiles()
        {
            var backupRootFolder = Path.Combine(Properties.Settings.Default.CloudBackupFolder, "Backup");
            var dateFolder = Path.Combine(backupRootFolder, DateTime.UtcNow.ToString("yyyy-MM-dd"));
            Directory.CreateDirectory(dateFolder);

            var files = _fileStorageService.GetFilesAsync(_localBackupFolder);
            foreach (var file in files)
            {
                var destFile = Path.Combine(dateFolder, Path.GetFileName(file));
                await _fileStorageService.CopyAsync(file, destFile);
            }

            _lastBackupDateTime = Properties.Settings.Default.LastBackupDateTime = DateTime.UtcNow;
            Properties.Settings.Default.Save();
        }


        public async Task RestoreFiles()
        {
            // Пока не реализовано
            throw new NotImplementedException();
        }

        public async Task DeleteBackupFiles()
        {
            var folders = _fileStorageService.GetFolderNames(_cloudBackupFolder);
            foreach (var folder in folders)
            {
                if (DateTime.TryParse(folder, out var date))
                    if ((DateTime.UtcNow - date).TotalDays > 6)
                        await _fileStorageService.DeleteAsync(Path.Combine(_cloudBackupFolder, folder));
            }
        }
    }
}
