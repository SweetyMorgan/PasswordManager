using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IClipboardService : IDisposable
    {
        public Task CopyAsync(SecureString password);
    }
}
