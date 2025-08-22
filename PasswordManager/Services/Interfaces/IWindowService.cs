using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface IWindowStateService
    {
        bool IsMainWindowMinimized { get; }
        bool IsModalDialogOpen { get; }
    }
}
