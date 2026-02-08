using PingTest.Utils;
using PingTest.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace PingTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public readonly PingViewModel viewModel = new();

        public MainWindow()
        {
            InitializeComponent();

            DataContext = viewModel;

            // viewModel.Add(SysSequence.NextValue, "Google Public DNS", "8.8.8.8");
            // viewModel.Add(SysSequence.NextValue, "Cloudflare DNS", "1.1.1.1");
            // viewModel.Add(SysSequence.NextValue, "Yandex Common DNS 1", "77.88.8.8");
            // viewModel.Add(SysSequence.NextValue, "Yandex Common DNS 2", "77.88.8.1");
            // viewModel.Add(SysSequence.NextValue, "Yandex Safe DNS 1", "77.88.8.88");
            // viewModel.Add(SysSequence.NextValue, "Yandex Safe DNS 2", "77.88.8.2");
            // viewModel.Add(SysSequence.NextValue, "Yandex Family DNS 1", "77.88.8.7");
            // viewModel.Add(SysSequence.NextValue, "Yandex Family DNS 2", "77.88.8.3");
            // viewModel.Add(SysSequence.NextValue, "windows_windowSTD3-2-6_128GB", "185.241.195.33");
            viewModel.Add(SysSequence.NextValue, "1.rz.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "2.rz.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "3.rz.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "4.rz.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "msk1.relay.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "msk2.relay.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "msk3.relay.rudesktop.ru");
            viewModel.Add(SysSequence.NextValue, "msk4.relay.rudesktop.ru");
            // viewModel.Add(SysSequence.NextValue, "youtube.com");

            viewModel.Refresh();
        }

        private void DeleteRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var parameter = button.CommandParameter as string;

                if (!string.IsNullOrEmpty(parameter))
                {
                    viewModel.Remove(parameter);
                }
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // viewModel.Save();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // viewModel.Load();
        }
    }
}