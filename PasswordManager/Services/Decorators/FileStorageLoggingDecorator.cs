
using System;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services.Decorators
{

    public class FileStorageLoggingDecorator : IFileStorageService
    {
        private readonly IFileStorageService _inner;
        private readonly ILogger _logger;

        public FileStorageLoggingDecorator(IFileStorageService inner, ILogger logger)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool Exists(string path)
        {
            return _logger.ExecuteLogged(() => _inner.Exists(path), nameof(Exists));
        }

        public async Task<byte[]> ReadAsync(string path)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.ReadAsync(path), nameof(ReadAsync));
        }

        public async Task WriteAsync(string path, byte[] data)
        {
            await _logger.ExecuteLoggedAsync(() => _inner.WriteAsync(path, data), nameof(WriteAsync));
        }

        public async Task CreateAsync(string path, byte[] data)
        {
            _logger.LogInfo($"Создание файла по пути: {path}");
            await _logger.ExecuteLoggedAsync(() => _inner.CreateAsync(path, data), nameof(CreateAsync));
            _logger.LogInfo($"Файл по пути {path} создан.");
        }

        public async Task<byte[]> ReadRangeAsync(string path, long offset, int count)
        {
            return await _logger.ExecuteLoggedAsync(() => _inner.ReadRangeAsync(path, offset, count), nameof(ReadRangeAsync));
        }

        public void Clear(string path)
        {
            _logger.LogInfo($"Начата очистка хранилища...");
            _inner.Clear(path);
            _logger.LogInfo($"Очистка хранилища завершена.");
        }

        public Task CopyAsync(string sourcePath, string destinationPath)
        {
            return _logger.ExecuteLoggedAsync(() => _inner.CopyAsync(sourcePath, destinationPath), nameof(CopyAsync));
        }
        public Task DeleteAsync(string path)
        {
            return _logger.ExecuteLoggedAsync(() => _inner.DeleteAsync(path), nameof(DeleteAsync));
        }
        public string[] GetFilesAsync(string folderPath)
        {
            return _logger.ExecuteLogged(() =>  _inner.GetFilesAsync(folderPath), nameof(GetFilesAsync));
        }

        public string[] GetFolderNames(string directoryPath)
        {
            return _logger.ExecuteLogged(() => _inner.GetFolderNames(directoryPath), nameof(GetFolderNames));
        }
    }

}
