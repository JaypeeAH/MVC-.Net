using System.Windows;
using System.Windows.Data;
using System.Globalization;
using CompassWpf.ViewModels;
using System;
using CompassWpf.Views;
using CompassWpf.Helpers;
using System.Windows.Controls;
using System.Linq;
using System.Windows.Media;
using CompassWpf.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView.WPF;
using LiveChartsCore.Measure;

namespace CompassWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly string _userEmail;
        private bool _isSidebarCollapsed = false;
        private bool _isMouseOverChart = false;

        public MainWindow(MainViewModel viewModel, string userEmail)
        {
            // Set the ViewModel and DataContext BEFORE InitializeComponent
            _viewModel = viewModel;
            _userEmail = userEmail;
            DataContext = _viewModel;
            
            InitializeComponent();

            // Create the LiveCharts CartesianChart in code-behind to avoid XAML compiler
            // assembly resolution issues with the pre-release LiveCharts WPF package.
            var trendChart = new CartesianChart
            {
                ZoomMode = ZoomAndPanMode.X,
                TooltipPosition = TooltipPosition.Top
            };
            trendChart.SetBinding(CartesianChart.SeriesProperty,
                new System.Windows.Data.Binding(nameof(MainViewModel.TrendSeries)));
            trendChart.SetBinding(CartesianChart.XAxesProperty,
                new System.Windows.Data.Binding(nameof(MainViewModel.TrendXAxes)));

            // Hover-aware scroll behaviour:
            //   - Mouse IS over the chart  → scroll zooms the chart (LiveCharts default)
            //   - Mouse is NOT over chart  → scroll is forwarded to the page ScrollViewer
            trendChart.MouseEnter += (_, _) => _isMouseOverChart = true;
            trendChart.MouseLeave += (_, _) => _isMouseOverChart = false;
            trendChart.PreviewMouseWheel += TrendChart_PreviewMouseWheel;

            TrendChartHost.Content = trendChart;

            // ViewModel is already initialized before window is created
            System.Diagnostics.Debug.WriteLine("[MainWindow] Constructor completed, ViewModel is already initialized");
            
            // Subscribe to theme changes
            ThemeManager.Instance.ThemeChanged += OnThemeChanged;
            UpdateThemeButton();
            
            // Populate filters after a short delay to ensure data is loaded
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Give time for data to load
            await System.Threading.Tasks.Task.Delay(500);
            PopulateFilters();
            PopulateAnalyticsFilters();
            
            // Subscribe to ViewModel property changes
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            }
        }

        private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
        }

        /// <summary>
        /// Hover-aware scroll/zoom for the trend chart.
        /// Mouse inside chart  → LiveCharts handles wheel as zoom/pan.
        /// Mouse outside chart → event is forwarded to the Analytics ScrollViewer.
        /// </summary>
        private void TrendChart_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        {
            if (_isMouseOverChart)
                return; // Inside → LiveCharts zooms the chart

            // Outside → forward to the page ScrollViewer
            e.Handled = true;
            var args = new System.Windows.Input.MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = UIElement.MouseWheelEvent
            };
            AnalyticsScrollViewer.RaiseEvent(args);
        }

        public void PopulateFilters()
        {
            // Populate template category filter
            if (TemplateCategoryFilter != null && _viewModel.AllTaskTemplates != null)
            {
                var categories = _viewModel.AllTaskTemplates
                    .Select(t => t.LSW_Category)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                TemplateCategoryFilter.Items.Clear();
                TemplateCategoryFilter.Items.Add(new ComboBoxItem { Content = "All Categories", IsSelected = true });
                foreach (var category in categories)
                {
                    TemplateCategoryFilter.Items.Add(new ComboBoxItem { Content = category });
                }
            }

            // Populate supervisor manager filter
            if (SupervisorManagerFilter != null && _viewModel.Supervisors != null)
            {
                var managers = _viewModel.Supervisors
                    .Select(s => s.LSW_ManagerEmail)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();

                SupervisorManagerFilter.Items.Clear();
                SupervisorManagerFilter.Items.Add(new ComboBoxItem { Content = "All Managers", IsSelected = true });
                foreach (var manager in managers)
                {
                    SupervisorManagerFilter.Items.Add(new ComboBoxItem { Content = manager });
                }
            }
        }

        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;

            if (_isSidebarCollapsed)
            {
                // Collapse sidebar - wider to show full icons
                SidebarColumn.Width = new GridLength(80);
                CollapseIcon.Text = "▶";
                
                // Hide text elements
                SidebarTitle.Visibility = Visibility.Collapsed;
                SidebarSubtitle.Visibility = Visibility.Collapsed;
                TasksText.Visibility = Visibility.Collapsed;
                DashboardText.Visibility = Visibility.Collapsed;
                ManagementText.Visibility = Visibility.Collapsed;
                ThemeText.Visibility = Visibility.Collapsed;
                UserEmailText.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Expand sidebar
                SidebarColumn.Width = new GridLength(250);
                CollapseIcon.Text = "◀";
                
                // Show text elements
                SidebarTitle.Visibility = Visibility.Visible;
                SidebarSubtitle.Visibility = Visibility.Visible;
                TasksText.Visibility = Visibility.Visible;
                DashboardText.Visibility = Visibility.Visible;
                ManagementText.Visibility = Visibility.Visible;
                ThemeText.Visibility = Visibility.Visible;
                UserEmailText.Visibility = Visibility.Visible;
            }
        }

        private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.Instance.ToggleTheme();
        }

        private void OnThemeChanged(object? sender, ThemeMode theme)
        {
            UpdateThemeButton();
        }

        private void UpdateThemeButton()
        {
            if (ThemeManager.Instance.CurrentTheme == ThemeMode.Dark)
            {
                if (ThemeIcon != null) ThemeIcon.Text = "☀️";
                if (ThemeText != null) ThemeText.Text = "Light Mode";
            }
            else
            {
                if (ThemeIcon != null) ThemeIcon.Text = "🌙";
                if (ThemeText != null) ThemeText.Text = "Dark Mode";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void StatusFilterComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.ComboBox comboBox && comboBox.SelectedItem is System.Windows.Controls.ComboBoxItem selectedItem)
            {
                _viewModel.StatusFilter = selectedItem.Content.ToString() ?? "All Tasks";
            }
        }

        private void DateFilterComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.ComboBox comboBox && comboBox.SelectedItem is System.Windows.Controls.ComboBoxItem selectedItem)
            {
                _viewModel.DashboardDateFilter = selectedItem.Content.ToString() ?? "This Month";
            }
        }

        private void AnalyticsDateFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.ComboBox comboBox && comboBox.SelectedItem is System.Windows.Controls.ComboBoxItem selectedItem)
            {
                _viewModel.AnalyticsDateFilter = selectedItem.Content.ToString() ?? "Last 90 Days";
                
                // Populate filters after data refresh
                Dispatcher.InvokeAsync(async () =>
                {
                    await System.Threading.Tasks.Task.Delay(500);
                    PopulateAnalyticsFilters();
                }, System.Windows.Threading.DispatcherPriority.Background);
            }
        }

        private void AnalyticsManagerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AnalyticsManagerFilter?.SelectedItem is ComboBoxItem item)
            {
                var manager = item.Content.ToString();
                _viewModel.AnalyticsManagerFilter = manager ?? "All Managers";
                
                // Cascade supervisor filter based on manager selection
                PopulateSupervisorFilterForManager(manager);
            }
        }
        
        private void PopulateSupervisorFilterForManager(string? managerEmail)
        {
            if (AnalyticsSupervisorFilter == null || _viewModel.Supervisors == null)
                return;
                
            IEnumerable<LSW_Supervisor> supervisors = _viewModel.Supervisors;
            
            // Filter supervisors by selected manager
            if (!string.IsNullOrEmpty(managerEmail) && managerEmail != "All Managers")
            {
                supervisors = supervisors.Where(s => s.LSW_ManagerEmail == managerEmail);
            }
            
            var supervisorNames = supervisors
                .Select(s => s.LSW_SupervisorName)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            
            AnalyticsSupervisorFilter.Items.Clear();
            AnalyticsSupervisorFilter.Items.Add(new ComboBoxItem { Content = "All Supervisors", IsSelected = true });
            
            foreach (var supervisor in supervisorNames)
            {
                AnalyticsSupervisorFilter.Items.Add(new ComboBoxItem { Content = supervisor });
            }
        }

        private void AnalyticsSupervisorFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AnalyticsSupervisorFilter?.SelectedItem is ComboBoxItem item)
            {
                var supervisor = item.Content.ToString();
                _viewModel.AnalyticsSupervisorFilter = supervisor ?? "All Supervisors";
            }
        }

        private void PopulateAnalyticsFilters()
        {
            // Populate manager filter
            if (AnalyticsManagerFilter != null && _viewModel.Supervisors != null)
            {
                var managers = _viewModel.Supervisors
                    .Select(s => s.LSW_ManagerEmail)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();

                AnalyticsManagerFilter.Items.Clear();
                AnalyticsManagerFilter.Items.Add(new ComboBoxItem { Content = "All Managers", IsSelected = true });
                foreach (var manager in managers)
                {
                    AnalyticsManagerFilter.Items.Add(new ComboBoxItem { Content = manager });
                }
            }

            // Populate supervisor filter
            if (AnalyticsSupervisorFilter != null && _viewModel.Supervisors != null)
            {
                var supervisors = _viewModel.Supervisors
                    .Select(s => s.LSW_SupervisorName)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                AnalyticsSupervisorFilter.Items.Clear();
                AnalyticsSupervisorFilter.Items.Add(new ComboBoxItem { Content = "All Supervisors", IsSelected = true });
                foreach (var supervisor in supervisors)
                {
                    AnalyticsSupervisorFilter.Items.Add(new ComboBoxItem { Content = supervisor });
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            ThemeManager.Instance.ThemeChanged -= OnThemeChanged;
            base.OnClosed(e);
        }

        // Template Search and Filter
        private void TemplateSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = TemplateSearchBox.Text.ToLower();
            var view = CollectionViewSource.GetDefaultView(_viewModel.AllTaskTemplates);
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                view.Filter = null;
            }
            else
            {
                view.Filter = obj =>
                {
                    if (obj is CompassWpf.Models.LSW_TaskTemplates task)
                    {
                        return task.TaskName.ToLower().Contains(searchText) ||
                               (task.LSW_Category?.ToLower().Contains(searchText) ?? false) ||
                               (task.LSW_TaskType?.ToLower().Contains(searchText) ?? false);
                    }
                    return false;
                };
            }
        }

        private void TemplateCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TemplateCategoryFilter.SelectedItem is ComboBoxItem item)
            {
                var category = item.Content.ToString();
                var view = CollectionViewSource.GetDefaultView(_viewModel.AllTaskTemplates);
                
                if (category == "All Categories")
                {
                    view.Filter = null;
                }
                else
                {
                    view.Filter = obj =>
                    {
                        if (obj is CompassWpf.Models.LSW_TaskTemplates task)
                        {
                            return task.LSW_Category == category;
                        }
                        return false;
                    };
                }
            }
        }

        private void DailyFilterChip_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var view = CollectionViewSource.GetDefaultView(_viewModel.AllTaskTemplates);
            view.Filter = obj =>
            {
                if (obj is CompassWpf.Models.LSW_TaskTemplates task)
                {
                    return task.LSW_TaskType?.ToLower() == "daily";
                }
                return false;
            };
        }

        private void LoadableFilterChip_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var view = CollectionViewSource.GetDefaultView(_viewModel.AllTaskTemplates);
            view.Filter = obj =>
            {
                if (obj is CompassWpf.Models.LSW_TaskTemplates task)
                {
                    return task.LSW_TaskType?.ToLower() == "loadable";
                }
                return false;
            };
        }

        // Supervisor Search and Filter
        private void SupervisorSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SupervisorSearchBox.Text.ToLower();
            var view = CollectionViewSource.GetDefaultView(_viewModel.Supervisors);
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                view.Filter = null;
            }
            else
            {
                view.Filter = obj =>
                {
                    if (obj is CompassWpf.Models.LSW_Supervisor supervisor)
                    {
                        return (supervisor.LSW_SupervisorName?.ToLower().Contains(searchText) ?? false) ||
                               (supervisor.Title?.ToLower().Contains(searchText) ?? false) ||
                               (supervisor.LSW_Department?.ToLower().Contains(searchText) ?? false) ||
                               (supervisor.LSW_Role?.ToLower().Contains(searchText) ?? false);
                    }
                    return false;
                };
            }
        }

        private void SupervisorManagerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SupervisorManagerFilter.SelectedItem is ComboBoxItem item)
            {
                var manager = item.Content.ToString();
                var view = CollectionViewSource.GetDefaultView(_viewModel.Supervisors);
                
                if (manager == "All Managers")
                {
                    view.Filter = null;
                }
                else
                {
                    view.Filter = obj =>
                    {
                        if (obj is CompassWpf.Models.LSW_Supervisor supervisor)
                        {
                            return supervisor.LSW_ManagerEmail == manager;
                        }
                        return false;
                    };
                }
            }
        }

        private void ActiveFilterChip_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var view = CollectionViewSource.GetDefaultView(_viewModel.Supervisors);
            view.Filter = obj =>
            {
                if (obj is CompassWpf.Models.LSW_Supervisor supervisor)
                {
                    return supervisor.LSW_IsActive == "Yes" || supervisor.LSW_IsActive == "Active";
                }
                return false;
            };
        }

        private void InactiveFilterChip_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var view = CollectionViewSource.GetDefaultView(_viewModel.Supervisors);
            view.Filter = obj =>
            {
                if (obj is CompassWpf.Models.LSW_Supervisor supervisor)
                {
                    return supervisor.LSW_IsActive == "No" || supervisor.LSW_IsActive == "Inactive";
                }
                return false;
            };
        }

        private void Button_Click_1()
        {

        }

        private void Button_Click_2()
        {

        }
    }

}