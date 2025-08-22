using PasswordManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PasswordManager.Views
{
    public partial class EditAccountView : Window
    {
        private EditAccountVM? _vm;

        public EditAccountView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is EditAccountVM vm)
            {
                if (_vm != null)
                {
                    _vm.RequestClose -= Vm_RequestClose;
                    _vm.PasswordGenerated -= OnPasswordUpdated;
                    AccountPassword.PasswordChanged -= AccountPassword_PasswordChanged;
                }

                _vm = vm;

                _vm.RequestClose += Vm_RequestClose;
                _vm.PasswordGenerated += OnPasswordUpdated;
                AccountPassword.PasswordChanged += AccountPassword_PasswordChanged;
            }
        }

        private void Vm_RequestClose(bool? result)
        {
            DialogResult = result;
            Close();
        }

        private void OnPasswordUpdated(SecureString securePassword)
        {
            Dispatcher.Invoke(() =>
            {
                string plain = SecureStringToString(securePassword);
                AccountPassword.Password = plain;
                ClearString(plain);
            });
        }

        private void AccountPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_vm == null) return;

            if (sender is PasswordBox pwdBox)
            {
                _vm.SetPassword(pwdBox.SecurePassword);
            }
        }

        private string SecureStringToString(SecureString secureString)
        {
            if (secureString == null)
                return string.Empty;

            IntPtr ptr = IntPtr.Zero;
            try
            {
                ptr = Marshal.SecureStringToBSTR(secureString);
                return Marshal.PtrToStringBSTR(ptr) ?? string.Empty;
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                    Marshal.ZeroFreeBSTR(ptr);
            }
        }

        private unsafe void ClearString(string s)
        {
            fixed (char* ptr = s)
            {
                for (int i = 0; i < s.Length; i++)
                    ptr[i] = '\0';
            }
        }
    }

}
