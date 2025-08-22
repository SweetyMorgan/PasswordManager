using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.ViewModels.Base
{
    public interface IErrorDisplayable
    {
        Task ShowErrorAsync(string message);
        Task ShowInfoAsync(string message);
    }
}
