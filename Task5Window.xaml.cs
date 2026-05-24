using System.Windows;
using Microsoft.Win32;
using System.IO;

namespace RPM_15
{
    public partial class Task5Window : Window
    {
        public Task5Window() => InitializeComponent();

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Текстовые файлы|*.txt|Все файлы|*.*"
            };
            if (ofd.ShowDialog() == true)
                txt1.Text = File.ReadAllText(ofd.FileName);
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

        private void Txt_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
        }
    }
}