using System.Windows;

namespace CompassWpf.Views
{
    public partial class ErrorWindow : Window
    {
        public ErrorWindow(string title, string message)
        {
            InitializeComponent();
            Title = title;
            ErrorMessage.Text = message;
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
