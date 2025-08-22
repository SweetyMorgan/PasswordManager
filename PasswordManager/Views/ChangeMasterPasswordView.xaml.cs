using System.Security;
using System.Windows;

namespace PasswordManager.Views
{
    public partial class ChangeMasterPasswordView : System.Windows.Controls.UserControl
    {
        private ChangeMasterPasswordVM? _currentVm;

        public ChangeMasterPasswordView()
        {
            InitializeComponent();
            DataContextChanged += ChangeMasterPasswordView_DataContextChanged;
        }

        private void ChangeMasterPasswordView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_currentVm != null)
            {
                _currentVm.PasswordChangeCompleted -= Vm_PasswordChangeCompleted;
                _currentVm.PropertyChanged -= Vm_PropertyChanged;
            }

            _currentVm = e.NewValue as ChangeMasterPasswordVM;

            if (_currentVm != null)
            {
                _currentVm.PasswordChangeCompleted += Vm_PasswordChangeCompleted;
                _currentVm.PropertyChanged += Vm_PropertyChanged;

                this.Visibility = Visibility.Visible;
            }
        }


        private void Vm_PasswordChangeCompleted()
        {
            Dispatcher.Invoke(() =>
            {
                OldPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            });
        }

        private void Vm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is ChangeMasterPasswordVM vm && e.PropertyName == nameof(vm.IsChangeCompleted) && vm.IsChangeCompleted)
            {
                Dispatcher.Invoke(() => Visibility = Visibility.Collapsed);
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ChangeMasterPasswordVM vm)
            {
                vm.ConfirmCommand.Execute(new SecureString[]
                {
                    OldPasswordBox.SecurePassword,
                    NewPasswordBox.SecurePassword,
                    ConfirmPasswordBox.SecurePassword
                });
            }
        }
    }
}
