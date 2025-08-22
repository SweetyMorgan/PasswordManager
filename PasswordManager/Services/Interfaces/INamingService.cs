using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface INamingService
    {
        string GetHashPath(string path);
        string SetHashPath(string path, long length);
    }
}
