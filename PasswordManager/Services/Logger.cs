using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services
{
    public class Logger : ILogger, IDisposable
    {
        private readonly StreamWriter _writer;
        private readonly object _lock = new();

        public Logger(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _writer = new StreamWriter(filePath, true) { AutoFlush = true };
        }

        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogWarning(string message, Exception? ex = null)
        {
            WriteLog("WARNING", message);
        }

        public void LogError(string message, Exception? ex = null)
        {
            var fullMessage = ex == null ? message : $"{message}. Exception: {ex.GetType().Name}: {ex.Message}";
            WriteLog("ERROR", fullMessage);
        }

        private void WriteLog(string level, string message)
        {
            lock (_lock)
            {
                var logLine = $"{DateTime.UtcNow:u} [{level}] {message}";
                _writer.WriteLine(logLine);
            }
        }

        public async Task<T> ExecuteLoggedAsync<T>(Func<Task<T>> func, string methodName)
        {
            try
            {
                LogInfo($"Start {methodName}");
                var result = await func();
                LogInfo($"End {methodName}");
                return result;
            }
            catch (Exception ex)
            {
                LogError($"Error is {methodName}", ex);
                throw;
            }
        }
        public async Task ExecuteLoggedAsync(Func<Task> func, string methodName)
        {
            try
            {
                LogInfo($"Start {methodName}");
                await func();
                LogInfo($"End {methodName}");
            }
            catch (Exception ex)
            {
                LogError($"Error in {methodName}", ex);
                throw;
            }
        }
        public T ExecuteLogged<T>(Func<T> func, string methodName)
        {
            try
            {
                LogInfo($"Start {methodName}");
                var result = func();
                LogInfo($"End {methodName}");
                return result;
            }
            catch (Exception ex)
            {
                LogError($"Error is {methodName}", ex);
                throw;
            }
        }

        public void Dispose()
        {
            _writer.Dispose();
        }
    }
}
