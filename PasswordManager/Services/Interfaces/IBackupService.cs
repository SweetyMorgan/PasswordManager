using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PasswordManager.Services.Interfaces
{
    public interface IBackupService
    {
        Task BackupFiles();
        Task RestoreFiles();
        Task DeleteBackupFiles();

    }
}
