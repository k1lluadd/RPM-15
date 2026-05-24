using System.Windows;
using System.Windows.Media;

namespace RPM_15
{
    public partial class Task1Window : Window
    {
        public Task1Window() => InitializeComponent();

        private void TxtInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (txtInput.Text.Length > 0 && System.Text.RegularExpressions.Regex.IsMatch(txtInput.Text, @"^[a-zA-Zа-яА-Я]+$"))
            {
                txtInput.Background = new SolidColorBrush(Colors.LightGreen);
                txtStatus.Text = "Корректные данные ✓";
                txtStatus.Foreground = new SolidColorBrush(Colors.DarkGreen);
            }
            else
            {
                txtInput.Background = new SolidColorBrush(Colors.LightCoral);
                txtStatus.Text = "Ошибка: введите только буквы";
                txtStatus.Foreground = new SolidColorBrush(Colors.DarkRed);
            }

            if (txtInput.Text.Length == 0)
            {
                txtInput.Background = new SolidColorBrush(Colors.White);
                txtStatus.Text = "Введите корректные данные";
                txtStatus.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }
    }
}