using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services.Interfaces
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception? ex = null);
        void LogWarning(string message, Exception? ex = null); 
        Task<T> ExecuteLoggedAsync<T>(Func<Task<T>> func, string methodname);
        Task ExecuteLoggedAsync(Func<Task> func, string methodName);
        T ExecuteLogged<T>(Func<T> func, string methodname);
    }
}
