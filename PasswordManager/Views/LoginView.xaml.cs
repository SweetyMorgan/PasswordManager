using PasswordManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PasswordManager.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : System.Windows.Controls.UserControl
    {
        public LoginView()
        {
            InitializeComponent();

            Loaded += (_, __) =>
            {
                if (DataContext is ManagerVM vm)
                    vm.ClearPasswordRequested += OnClearPassword;
            };
        }

        private void OnClearPassword(object sender, EventArgs e)
        {
            PasswordInput.Clear();
        }
    }
}
