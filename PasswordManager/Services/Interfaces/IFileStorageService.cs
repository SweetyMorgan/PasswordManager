using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IFileStorageService
    {
        bool Exists(string path);
        Task<byte[]> ReadAsync(string path);
        Task WriteAsync(string path, byte[] data);
        Task CreateAsync(string path, byte[] data);
        Task<byte[]> ReadRangeAsync(string path, long offset, int count);
        Task CopyAsync(string sourcePath, string destinationPath);
        Task DeleteAsync(string path);
        void Clear(string path);
        string[] GetFilesAsync(string folderPath);
        string[] GetFolderNames(string directoryPath);
    }
}
