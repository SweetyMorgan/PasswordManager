using PasswordManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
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
using System.Windows.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PasswordManager.Views
{
    /// <summary>
    /// Логика взаимодействия для ShowPasswordView.xaml
    /// </summary>
    public partial class ShowPasswordView : Window
    {
        public ShowPasswordView()
        {
            InitializeComponent();
            DataContextChanged += (s, e) =>
            {
                if (e.OldValue is ShowPasswordVM oldVm)
                {
                    oldVm.InjectPasswordToUI -= Inject;
                    oldVm.ClearPasswordFromUI -= Clear;
                }

                if (e.NewValue is ShowPasswordVM vm)
                {
                    vm.InjectPasswordToUI += Inject;
                    vm.ClearPasswordFromUI += Clear;

                    vm.RequestClose += result =>
                    {
                        DialogResult = result;
                        Close();
                    };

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

        private void Inject(string plain)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => Inject(plain));
                return;
            }
            VisiblePasswordTextBox.Text = plain;
        }

        private void Clear()
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(Clear);
                return;
            }
            VisiblePasswordTextBox.Clear();
        }
    }
}
