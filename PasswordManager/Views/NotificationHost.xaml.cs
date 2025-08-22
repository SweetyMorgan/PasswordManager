using PasswordManager.Services;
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
    /// Логика взаимодействия для NotificationHost.xaml
    /// </summary>
    public partial class NotificationHost : System.Windows.Controls.UserControl
    {
        public NotificationService NotificationService => NotificationService.Instance;
        public NotificationHost()
        {
            InitializeComponent();
            DataContext = NotificationService;
        }
    }
}
