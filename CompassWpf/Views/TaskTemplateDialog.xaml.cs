using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CompassWpf.Models;

namespace CompassWpf.Views
{
    public partial class TaskTemplateDialog : Window
    {
        public LSW_TaskTemplates TaskTemplate { get; private set; }

        public TaskTemplateDialog(LSW_TaskTemplates? existingTask = null)
        {
            InitializeComponent();

            if (existingTask != null)
            {
                TaskTemplate = existingTask;
                TaskNameTextBox.Text = existingTask.TaskName;
                DescriptionTextBox.Text = existingTask.LSW_Description;
                
                // Set category - either select from list or set as custom text
                if (!string.IsNullOrWhiteSpace(existingTask.LSW_Category))
                {
                    var categoryItem = CategoryComboBox.Items.OfType<ComboBoxItem>()
                        .FirstOrDefault(item => item.Content.ToString() == existingTask.LSW_Category);
                    if (categoryItem != null)
                    {
                        CategoryComboBox.SelectedItem = categoryItem;
                    }
                    else
                    {
                        CategoryComboBox.Text = existingTask.LSW_Category;
                    }
                }
                
                TaskTypeComboBox.SelectedIndex = existingTask.LSW_TaskType.ToLower() == "daily" ? 0 : 1;
                HeaderText.Text = "Edit Task Template";
            }
            else
            {
                TaskTemplate = new LSW_TaskTemplates();
                TaskTypeComboBox.SelectedIndex = 0;
                HeaderText.Text = "Add Task Template";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskNameTextBox.Text))
            {
                MessageBox.Show("Task name is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TaskTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Task type is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryComboBox.Text))
            {
                MessageBox.Show("Category is required.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TaskTemplate.TaskName = TaskNameTextBox.Text;
            TaskTemplate.LSW_Description = DescriptionTextBox.Text;
            TaskTemplate.LSW_Category = CategoryComboBox.Text;
            TaskTemplate.LSW_TaskType = ((ComboBoxItem)TaskTypeComboBox.SelectedItem).Content.ToString() ?? "Daily";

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
