using PasswordManager.Services.Interfaces;
using System.IO;

namespace PasswordManager.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly INamingService _namingService;

        public FileStorageService(INamingService namingService)
        {
            _namingService = namingService ?? throw new ArgumentNullException(nameof(namingService));
        }

        public bool Exists(string path)
        {
            var hashPath = GetHashFromPath(path);
            var exists = File.Exists(hashPath);
            return exists;
        }

        public async Task<byte[]> ReadAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be null or empty.", nameof(path));

            var hashPath = GetHashFromPath(path);
            var plainBytes = await File.ReadAllBytesAsync(hashPath);
            return plainBytes;
        }

        public async Task WriteAsync(string path, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be null or empty.", nameof(path));

            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var hashPath = GetHashFromPath(path);
            if (File.Exists(hashPath))
                await File.WriteAllBytesAsync(hashPath, data);
            else
            {
                await CreateAsync(path, data);
                hashPath = GetHashFromPath(path);
            }

            var fileInfo = new FileInfo(hashPath);
            var newPath = SetPathFromName(path, fileInfo.Length);

            if (!string.Equals(hashPath, newPath, StringComparison.OrdinalIgnoreCase))
            {
                if (File.Exists(newPath))
                {
                    File.Delete(newPath);
                }
                File.Move(hashPath, newPath);
            }
        }


        public async Task CreateAsync(string path, byte[] data)
        {
            if (Exists(path))
                throw new InvalidOperationException($"File '{path}' already exists.");

            var hashPath = SetPathFromName(path, data.Length);
            await File.WriteAllBytesAsync(hashPath, data);
        }

        public async Task<byte[]> ReadRangeAsync(string path, long offset, int count)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be null or empty.", nameof(path));
            
            var hashPath = GetHashFromPath(path);
            byte[] buffer = new byte[count];
            using (var readStream = File.OpenRead(hashPath))
            {
                if (offset > readStream.Length)
                    throw new ArgumentOutOfRangeException(nameof(offset), "Offset is beyond the end of the file.");

                readStream.Seek(offset, SeekOrigin.Begin);

                int bytesRead = 0, totalBytesRead = 0;
                while (totalBytesRead < count && (bytesRead = await  readStream.ReadAsync(buffer, totalBytesRead, count - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;
                }
                if (totalBytesRead < count)
                {
                    Array.Resize(ref buffer, totalBytesRead);
                }
            }

            return buffer;
        }

        public Task CopyAsync(string sourcePath, string destinationPath)
        {
            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Файл не найден!");
            var destinationDir = Path.GetDirectoryName(destinationPath);
            if (!Directory.Exists(destinationDir))
                throw new DirectoryNotFoundException("Папка назначения не существует");
            File.Copy(sourcePath, destinationPath, false);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Путь для удаления не найден!");

            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
            else
            {
                throw new FileNotFoundException("Путь не является ни файлом, ни папкой.");
            }

            return Task.CompletedTask;
        }

        public string[] GetFilesAsync(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Папка {folderPath} не найдена!");

            var files = Directory.GetFiles(folderPath);
            return files;
        }

        private string GetHashFromPath(string path)
        {
            return _namingService.GetHashPath(path);
        }

        private string SetPathFromName(string name, long length)
        {
            return _namingService.SetHashPath(name, length);
        }

        public void Clear(string path)
        {
            var hashedPath = GetHashFromPath(path);
            if (File.Exists(hashedPath))
                File.Delete(hashedPath);
        }

        public string[] GetFolderNames(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Путь {directoryPath} не найден!");

            var names = Directory.GetDirectories(directoryPath);
            return names;
        }
    }
}
