using PasswordManager.Models;

namespace PasswordManager.Notifiers
{
    public static class SettingsNotifier
    {
        public static event Action<WindowPositionMode> WindowPositionChanged;
        public static event Action<int> PasswordMemoryHoldSecondsChanged;
        public static event Action<int> SessionTimeoutChanged;
        public static void Notify(int seconds)
        {
            PasswordMemoryHoldSecondsChanged?.Invoke(seconds);
        }

        public static void Notify(WindowPositionMode mode)
        {
            WindowPositionChanged?.Invoke(mode);
        }

        public static void NotifyTimeout(int seconds)
        {
            SessionTimeoutChanged?.Invoke(seconds);
        }
    }

}
