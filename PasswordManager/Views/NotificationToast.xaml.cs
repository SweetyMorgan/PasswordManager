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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PasswordManager.Views
{
    /// <summary>
    /// Логика взаимодействия для NotificationToast.xaml
    /// </summary>
    public partial class NotificationToast : System.Windows.Controls.UserControl
    {
        public NotificationToast()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty IsVisibleProperty =
            DependencyProperty.Register("IsVisible", typeof(bool), typeof(NotificationToast),
                new PropertyMetadata(false, OnIsVisibleChanged));

        public bool IsVisible
        {
            get => (bool)GetValue(IsVisibleProperty);
            set => SetValue(IsVisibleProperty, value);
        }

        private static void OnIsVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NotificationToast)d;
            bool visible = (bool)e.NewValue;
            if (visible)
                control.ShowAnimation();
            else
                control.HideAnimation();
        }

        private void ShowAnimation()
        {
            var sb = new Storyboard();

            var opacityAnim = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(300)));
            Storyboard.SetTarget(opacityAnim, this);
            Storyboard.SetTargetProperty(opacityAnim, new PropertyPath("Opacity"));

            var translateAnim = new DoubleAnimation(-20, 0, new Duration(TimeSpan.FromMilliseconds(300)));
            Storyboard.SetTarget(translateAnim, translateTransform);
            Storyboard.SetTargetProperty(translateAnim, new PropertyPath(TranslateTransform.YProperty));

            sb.Children.Add(opacityAnim);
            sb.Children.Add(translateAnim);

            sb.Begin();
        }

        private void HideAnimation()
        {
            var sb = new Storyboard();

            var opacityAnim = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(300)));
            Storyboard.SetTarget(opacityAnim, this);
            Storyboard.SetTargetProperty(opacityAnim, new PropertyPath("Opacity"));

            var translateAnim = new DoubleAnimation(0, -20, new Duration(TimeSpan.FromMilliseconds(300)));
            Storyboard.SetTarget(translateAnim, translateTransform);
            Storyboard.SetTargetProperty(translateAnim, new PropertyPath(TranslateTransform.YProperty));

            sb.Children.Add(opacityAnim);
            sb.Children.Add(translateAnim);

            sb.Begin();
        }
    }
}
