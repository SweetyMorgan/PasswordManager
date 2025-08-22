using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Models
{
    internal static class ClipboardHost
    {
        private static readonly Thread _sta;
        private static readonly AutoResetEvent _signal = new(false);
        private static Action _action = null!;

        static ClipboardHost()
        {
            _sta = new Thread(Run) { IsBackground = true, Name = "ClipboardHost" };
            _sta.SetApartmentState(ApartmentState.STA);
            _sta.Start();
        }

        private static void Run()
        {
            while (true)
            {
                _signal.WaitOne();
                _action();
            }
        }

        public static void Invoke(Action action)
        {
            _action = action;
            _signal.Set();
        }
    }

}
