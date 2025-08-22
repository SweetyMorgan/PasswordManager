using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IClearable
    {
        string FilePath { get; }
        IFileStorageService FileStorageService { get; }
        Task Clear()
        {
            return Task.Run(() => FileStorageService.Clear(FilePath));
        }

    }
}
