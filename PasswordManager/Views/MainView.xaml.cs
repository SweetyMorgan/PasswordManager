using PasswordManager.Services;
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
using System.Windows.Threading;

namespace PasswordManager.Views
{
    /// <summary>
    /// Логика взаимодействия для MainView.xaml
    /// </summary>
    public partial class MainView : System.Windows.Controls.UserControl
    {
        public MainView()
        {
            InitializeComponent();
            DataContextChanged += (s, e) =>
            {
                if (e.NewValue is AccountsVM vm)
                {
                    vm.ShowCopiedMessage += () => ShowCopyPopup();
                }
            };
        }

        private void ShowCopyPopup()
        {
            var pos = System.Windows.Forms.Control.MousePosition;

            CopyPopup.HorizontalOffset = pos.X + 10;
            CopyPopup.VerticalOffset = pos.Y + 10;
            CopyPopup.IsOpen = true;

            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };

            timer.Tick += (s, e) =>
            {
                CopyPopup.IsOpen = false;
                timer.Stop();
            };

            timer.Start();
        }
    }
}
