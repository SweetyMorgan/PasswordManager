using PasswordManager.Services.Interfaces;

namespace PasswordManager.Services
{
    public class SettingsService : ISettingsService
    {
        public T GetValue<T>(string key, T defaultValue = default)
        {
            if (Properties.Settings.Default.Properties.Cast<System.Configuration.SettingsProperty>().Any(p => p.Name == key))
            {
                object value = Properties.Settings.Default[key];
                if (value is T variable)
                    return variable;
            }
            return defaultValue;
        }

        public void SetValue<T>(string key, T value)
        {
            if (Properties.Settings.Default.Properties.Cast<System.Configuration.SettingsProperty>().Any (p => p.Name == key))
            {
                Properties.Settings.Default[key] = value;
            }
            else
            {
                throw new ArgumentException($"Настройка с ключом '{key}' не найдена.");
            }
        }

        public void Save()
        {
            Properties.Settings.Default.Save();
        }
    }
}
