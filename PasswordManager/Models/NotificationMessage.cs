using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PasswordManager.Models
{
    public class NotificationMessage : INotifyPropertyChanged
    {
        private bool _isVisible;
        public string Text { get; set; }
        public bool IsError { get; set; }

        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                _isVisible = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
