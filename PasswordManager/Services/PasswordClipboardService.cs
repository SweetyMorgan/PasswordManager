using PasswordManager.Models;
using PasswordManager.Services.Interfaces;
using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace PasswordManager.Services
{
    public sealed class PasswordClipboardService : IClipboardService, IDisposable
    {
        private SecureString? _currentPassword;
        private DateTime _clipboardClearTime = DateTime.MinValue;
        private readonly object _lock = new();

        private CancellationTokenSource? _ctsClear;
        private readonly Dispatcher _dispatcher;
        private readonly int ttlMs = Properties.Settings.Default.PasswordMemoryHoldSeconds * 60;

        public PasswordClipboardService()
        {
            _dispatcher = Dispatcher.CurrentDispatcher;
        }

        public async Task CopyAsync(SecureString password)
        {
            lock (_lock)
            {
                _ctsClear?.Cancel();
                _ctsClear?.Dispose();

                _currentPassword?.Dispose();
                _currentPassword = password.Copy();

                _clipboardClearTime = DateTime.UtcNow.AddMilliseconds(ttlMs);

                _ctsClear = new CancellationTokenSource();
            }

            CopyPasswordToClipboard(_currentPassword);

            _ = ClearClipboardAfterDelayAsync(_ctsClear.Token);

            await Task.CompletedTask;
        }

        private void CopyPasswordToClipboard(SecureString password)
        {
            string plainText = string.Empty;
            IntPtr bstr = IntPtr.Zero;

            try
            {
                bstr = Marshal.SecureStringToBSTR(password);
                plainText = Marshal.PtrToStringBSTR(bstr) ?? throw new InvalidOperationException("Не удалось получить строку из SecureString.");

                RunInStaThread(() =>
                {
                    System.Windows.Clipboard.SetDataObject(plainText, true);
                });
            }
            finally
            {
                if (!string.IsNullOrEmpty(plainText))
                {
                    SecureClearString(ref plainText);
                }
                if (bstr != IntPtr.Zero)
                {
                    Marshal.ZeroFreeBSTR(bstr);
                }
            }
        }

        private async Task ClearClipboardAfterDelayAsync(CancellationToken token)
        {
            try
            {
                DateTime clearTimeCopy;
                lock (_lock)
                {
                    clearTimeCopy = _clipboardClearTime;
                }

                var delay = clearTimeCopy - DateTime.UtcNow;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, token);
                }

                if (!token.IsCancellationRequested)
                {
                    RunInStaThread(() => System.Windows.Clipboard.Clear());

                    lock (_lock)
                    {
                        _currentPassword?.Dispose();
                        _currentPassword = null;
                    }
                }
            }
            catch (TaskCanceledException)
            {
                
            }
        }

      
        private void RunInStaThread(Action action)
        {
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                    DispatcherFrame frame = new DispatcherFrame();
                    Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
                        new DispatcherOperationCallback(obj =>
                        {
                            frame.Continue = false;
                            return null;
                        }), null);
                    Dispatcher.PushFrame(frame);
                }
                catch
                {

                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }

        private static void SecureClearString(ref string str)
        {
            unsafe
            {
                fixed (char* ptr = str)
                {
                    for (int i = 0; i < str.Length; i++)
                        ptr[i] = '\0';
                }
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _ctsClear?.Cancel();
                _ctsClear?.Dispose();
                _ctsClear = null;

                _currentPassword?.Dispose();
                _currentPassword = null;
                _clipboardClearTime = DateTime.MinValue;
            }
        }
    }
}
