using System.Windows;
using System.Windows.Media.Animation;

namespace RPM_15
{
    public partial class Task3Window : Window
    {
        public Task3Window()
        {
            InitializeComponent();
            MainFrame.Navigate(new Page1());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack) MainFrame.GoBack();
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoForward) MainFrame.GoForward();
        }

        private void BtnPage1_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Page1());
        }

        private void BtnPage2_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Page2());
        }

        private void BtnPage3_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Page3());
        }
    }
}