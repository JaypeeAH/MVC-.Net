using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace CompassWpf.Views
{
    public partial class CustomTaskDialog : Window
    {
        public string TaskName => TaskNameTextBox.Text;
        public string Category => CategoryComboBox.SelectedItem as string ?? "";
        public string Description => DescriptionTextBox.Text;

        public CustomTaskDialog(List<string> categories)
        {
            InitializeComponent();
            
            // Set default task name
            TaskNameTextBox.Text = "Other Task";
            
            // Populate categories
            foreach (var category in categories.Where(c => c != "All Categories"))
            {
                CategoryComboBox.Items.Add(category);
            }
            
            if (CategoryComboBox.Items.Count > 0)
            {
                CategoryComboBox.SelectedIndex = 0;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskName))
            {
                MessageBox.Show("Please enter a task name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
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
