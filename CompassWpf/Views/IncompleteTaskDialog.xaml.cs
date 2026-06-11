using System.Windows;
using System.Windows.Controls;

namespace CompassWpf.Views
{
    public partial class IncompleteTaskDialog : Window
    {
        public string Reason { get; private set; } = string.Empty;
        public string Comments => CommentsTextBox.Text;

        public IncompleteTaskDialog()
        {
            InitializeComponent();
            ReasonComboBox.SelectedIndex = 0;
        }

        private void ReasonComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ReasonComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                Reason = selectedItem.Content?.ToString() ?? string.Empty;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ReasonComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a reason.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ReasonComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                Reason = selectedItem.Content?.ToString() ?? string.Empty;
                
                // Check if "Others (please specify)" is selected and comments are empty
                if (Reason.Contains("Others") && string.IsNullOrWhiteSpace(CommentsTextBox.Text))
                {
                    MessageBox.Show("Please provide additional details in the comments field when selecting 'Others'.", 
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    CommentsTextBox.Focus();
                    return;
                }
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
