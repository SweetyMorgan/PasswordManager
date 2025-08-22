using PasswordManager.Models;
using PasswordManager.Notifiers;
using PasswordManager.ViewModels;
using PasswordManager.ViewModels.Interfaces;
using System.ComponentModel;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace PasswordManager
{
    public partial class MainWindow : Window
    {
        public static class WindowPositionHelper
        {
            const double MinWidth = 600;
            const double MinHeight = 380;

            public static void PositionWindow(Window window, WindowPositionMode mode)
            {
                var screen = Screen.PrimaryScreen;
                var source = PresentationSource.FromVisual(window) as HwndSource;
                if (source == null)
                {
                    window.Loaded += (_, __) => PositionWindow(window, mode);
                    return;
                }
                Matrix transformToDevice = source.CompositionTarget.TransformToDevice;
                double dpiX = transformToDevice.M11;
                double dpiY = transformToDevice.M22;
                var workingArea = screen.WorkingArea;
                double screenWidth = workingArea.Width / dpiX;
                double screenHeight = workingArea.Height / dpiY;
                double screenLeft = workingArea.Left / dpiX;
                double screenTop = workingArea.Top / dpiY;

                if (mode == WindowPositionMode.Free)
                {
                    window.ResizeMode = ResizeMode.CanResize;
                }
                else
                {
                    window.ResizeMode = ResizeMode.NoResize;
                }

                double desiredWidth = 0.3 * screenWidth;
                double desiredHeight = 0.3 * screenHeight;

                if (mode == WindowPositionMode.Left || mode == WindowPositionMode.Right)
                {
                    desiredWidth = 0.3 * screenHeight;
                    desiredHeight = 0.3 * screenWidth;
                }
                else
                {
                    desiredWidth = 0.3 * screenWidth;
                    desiredHeight = 0.3 * screenHeight;
                }

                window.Width = (desiredWidth < MinWidth) ? MinWidth : desiredWidth;
                window.Height = (desiredHeight < MinHeight) ? MinHeight : desiredHeight;

                switch (mode)
                {
                    case WindowPositionMode.TopLeft:
                        window.Left = screenLeft;
                        window.Top = screenTop;
                        break;
                    case WindowPositionMode.Top:
                        window.Left = screenLeft + (screenWidth - window.Width) / 2;
                        window.Top = screenTop;
                        break;
                    case WindowPositionMode.TopRight:
                        window.Left = screenLeft + screenWidth - window.Width;
                        window.Top = screenTop;
                        break;
                    case WindowPositionMode.Right:
                        window.Left = screenLeft + screenWidth - window.Width;
                        window.Top = screenTop + (screenHeight - window.Height) / 2;
                        break;
                    case WindowPositionMode.BottomRight:
                        window.Left = screenLeft + screenWidth - window.Width;
                        window.Top = screenTop + screenHeight - window.Height;
                        break;
                    case WindowPositionMode.Bottom:
                        window.Left = screenLeft + (screenWidth - window.Width) / 2;
                        window.Top = screenTop + screenHeight - window.Height;
                        break;
                    case WindowPositionMode.BottomLeft:
                        window.Left = screenLeft;
                        window.Top = screenTop + screenHeight - window.Height;
                        break;
                    case WindowPositionMode.Left:
                        window.Left = screenLeft;
                        window.Top = screenTop + (screenHeight - window.Height) / 2;
                        break;
                    case WindowPositionMode.Free:
                    default:
                        break;
                }
            }

        }

        public MainWindow()
        {
            InitializeComponent();
            this.Deactivated += MainWindow_Deactivated;
            this.StateChanged += MainWindow_StateChanged;
            Loaded += (_, __) =>
            {
                if (Enum.TryParse(Properties.Settings.Default.WindowPositionMode, out WindowPositionMode mode))
                {
                    WindowPositionHelper.PositionWindow(this, mode);
                }
            };

            DataContextChanged += (s, e) =>
            {
                if (e.NewValue is ManagerVM vm)
                {
                    vm.HideToTray += () => HideToTray();
                }
                if (e.OldValue is INotifyPropertyChanged oldVm)
                    oldVm.PropertyChanged -= Vm_PropertyChanged;

                if (e.NewValue is INotifyPropertyChanged newVm)
                    newVm.PropertyChanged += Vm_PropertyChanged;

                UpdateWindowPosition();
            };
        }
        private void Vm_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IWindowPositioner.WindowPosition))
                UpdateWindowPosition();
        }

        private void UpdateWindowPosition()
        {
            if (DataContext is IWindowPositioner vm)
            {
                WindowPositionHelper.PositionWindow(this, vm.WindowPosition);
            }
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            this.Hide();
        }

        private void HideToTray()
        {
            this.WindowState = WindowState.Minimized;
            this.Hide();
        }
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            SettingsNotifier.WindowPositionChanged -= mode =>
            {
                WindowPositionHelper.PositionWindow(this, mode);
            };
        }
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void MainWindow_Deactivated(object sender, EventArgs e)
        {
            if (DataContext is AccountsVM vm)
                vm.LockSession();
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Minimized && DataContext is AccountsVM vm)
                vm.LockSession();
        }
    }
}