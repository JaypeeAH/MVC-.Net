using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CompassWpf.Models;

namespace CompassWpf.Views
{
    public partial class AssignTaskDialog : Window
    {
        private List<LSW_TaskTemplates> _allTasks;
        private List<LSW_Supervisor> _allSupervisors;
        private CollectionViewSource _tasksViewSource;
        private CollectionViewSource _supervisorsViewSource;

        public List<LSW_TaskTemplates> SelectedTasks => TasksListBox.SelectedItems.Cast<LSW_TaskTemplates>().ToList();
        public List<LSW_Supervisor> SelectedSupervisors => SupervisorsListBox.SelectedItems.Cast<LSW_Supervisor>().ToList();

        public AssignTaskDialog(List<LSW_TaskTemplates> tasks, List<LSW_Supervisor> supervisors)
        {
            InitializeComponent();
            
            // Filter to only show loadable tasks
            _allTasks = tasks.Where(t => t.LSW_TaskType != null && t.LSW_TaskType.Equals("Loadable", StringComparison.OrdinalIgnoreCase)).ToList();
            _allSupervisors = supervisors;
            
            // Setup CollectionViewSource for filtering
            _tasksViewSource = new CollectionViewSource { Source = _allTasks };
            _supervisorsViewSource = new CollectionViewSource { Source = _allSupervisors };
            
            TasksListBox.ItemsSource = _tasksViewSource.View;
            SupervisorsListBox.ItemsSource = _supervisorsViewSource.View;
            
            // Populate category filter
            var categories = tasks.Select(t => t.LSW_Category).Distinct().Where(c => !string.IsNullOrEmpty(c)).ToList();
            foreach (var category in categories)
            {
                TaskCategoryFilterComboBox.Items.Add(new ComboBoxItem { Content = category });
            }
            
            // Populate manager filter
            var managers = supervisors.Select(s => s.LSW_ManagerEmail).Distinct().Where(m => !string.IsNullOrEmpty(m)).ToList();
            foreach (var manager in managers)
            {
                ManagerFilterComboBox.Items.Add(new ComboBoxItem { Content = manager });
            }
            
            // Setup selection changed handlers
            TasksListBox.SelectionChanged += (s, e) => UpdateTaskCount();
            SupervisorsListBox.SelectionChanged += (s, e) => UpdateSupervisorCount();
        }

        private void UpdateTaskCount()
        {
            TaskSelectedCountText.Text = $"Selected: {TasksListBox.SelectedItems.Count} tasks";
        }

        private void UpdateSupervisorCount()
        {
            SupervisorSelectedCountText.Text = $"Selected: {SupervisorsListBox.SelectedItems.Count} supervisors";
        }

        private void TaskCategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_tasksViewSource == null) return;
            
            var selectedItem = TaskCategoryFilterComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;
            
            var selectedCategory = selectedItem.Content.ToString();
            
            if (selectedCategory == "All Categories")
            {
                _tasksViewSource.View.Filter = null;
            }
            else
            {
                _tasksViewSource.View.Filter = obj =>
                {
                    var task = obj as LSW_TaskTemplates;
                    return task != null && task.LSW_Category == selectedCategory;
                };
            }
        }

        private void ManagerFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_supervisorsViewSource == null) return;
            
            var selectedItem = ManagerFilterComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;
            
            var selectedManager = selectedItem.Content.ToString();
            
            if (selectedManager == "All Managers")
            {
                _supervisorsViewSource.View.Filter = null;
            }
            else
            {
                _supervisorsViewSource.View.Filter = obj =>
                {
                    var supervisor = obj as LSW_Supervisor;
                    return supervisor != null && supervisor.LSW_ManagerEmail == selectedManager;
                };
            }
        }

        private void Assign_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItems.Count == 0 || SupervisorsListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one task and one supervisor.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedTasks = SelectedTasks;
            var selectedSupervisors = SelectedSupervisors;
            var totalAssignments = selectedTasks.Count * selectedSupervisors.Count;

            var result = MessageBox.Show(
                $"You are about to assign {selectedTasks.Count} task(s) to {selectedSupervisors.Count} supervisor(s).\n\n" +
                $"This will create {totalAssignments} task assignment(s).\n\n" +
                $"Do you want to continue?",
                "Confirm Bulk Assignment",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SelectAllTasks_Click(object sender, RoutedEventArgs e)
        {
            TasksListBox.SelectAll();
            UpdateTaskCount();
        }

        private void ClearAllTasks_Click(object sender, RoutedEventArgs e)
        {
            TasksListBox.UnselectAll();
            UpdateTaskCount();
        }

        private void SelectAllSupervisors_Click(object sender, RoutedEventArgs e)
        {
            SupervisorsListBox.SelectAll();
            UpdateSupervisorCount();
        }

        private void ClearAllSupervisors_Click(object sender, RoutedEventArgs e)
        {
            SupervisorsListBox.UnselectAll();
            UpdateSupervisorCount();
        }
    }
}

