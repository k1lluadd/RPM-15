using System.Windows;

namespace RPM_15
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void BtnEx1_Click(object sender, RoutedEventArgs e) => new Example1Window().ShowDialog();
        private void BtnEx2_Click(object sender, RoutedEventArgs e) => new Example2Window().ShowDialog();
        private void BtnTask1_Click(object sender, RoutedEventArgs e) => new Task1Window().ShowDialog();
        private void BtnTask2_Click(object sender, RoutedEventArgs e) => new Task2Window().ShowDialog();
        private void BtnTask3_Click(object sender, RoutedEventArgs e) => new Task3Window().ShowDialog();
        private void BtnTask4_Click(object sender, RoutedEventArgs e) => new Task4Window().ShowDialog();
        private void BtnTask5_Click(object sender, RoutedEventArgs e) => new Task5Window().ShowDialog();
    }
}