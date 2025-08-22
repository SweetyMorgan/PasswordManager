using PasswordManager.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PasswordManager.Services
{
    public class WindowStateService : IWindowStateService
    {
        private readonly Window _mainWindow;

        public WindowStateService(Window mainWindow)
        {
            _mainWindow = mainWindow;
        }

        public bool IsMainWindowMinimized => _mainWindow.WindowState == WindowState.Minimized;

        public bool IsModalDialogOpen
        {
            get
            {
                return _mainWindow.OwnedWindows.Cast<Window>().Any(w => w.IsVisible && w.IsActive);
            }
        }
    }
}
