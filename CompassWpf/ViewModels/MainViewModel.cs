using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using ClosedXML.Excel;
using CompassWpf.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CompassWpf.Services;
using System.ComponentModel;
using CompassWpf.Data;
using Microsoft.EntityFrameworkCore;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Defaults;
using SkiaSharp;
using System;
using System.Collections.Generic;

namespace CompassWpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ITaskService _taskService;
        private readonly ISupervisorService _supervisorService;
        private readonly IDashboardService _dashboardService;
        private readonly IDbContextFactory<CompassDbContext> _contextFactory;

        private string _currentUserEmail = string.Empty;
        private LSW_Supervisor? _currentUser;
        private bool _isManager;
        private bool _isAdmin;
        private string _selectedView = "Tasks";
        private string _statusFilter = "All Tasks";
        private bool _isLoadableTasksPanelOpen = false;
        private string _dashboardDateFilter = "This Month";
        private bool _isLoadingDailyTasks = false;
        private string _categoryFilter = "All Categories";

        // _writeLock  – serialises DB writes (Complete / Incomplete). One write at a time.
        // _refreshLock – serialises UI refresh reads. Coalesces rapid repeat calls into one.
        private readonly SemaphoreSlim _writeLock   = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);
        private volatile bool _refreshPending = false;

        public MainViewModel(ITaskService taskService, ISupervisorService supervisorService, IDashboardService dashboardService, IDbContextFactory<CompassDbContext> contextFactory)
        {
            _taskService = taskService;
            _supervisorService = supervisorService;
            _dashboardService = dashboardService;
            _contextFactory = contextFactory;

            Tasks = new ObservableCollection<LSW_Checklist>();
            FilteredTasks = new ObservableCollection<LSW_Checklist>();
            LoadableTaskTemplates = new ObservableCollection<LSW_TaskTemplates>();
            FilteredLoadableTaskTemplates = new ObservableCollection<LSW_TaskTemplates>();
            AllTaskTemplates = new ObservableCollection<LSW_TaskTemplates>();
            Supervisors = new ObservableCollection<LSW_Supervisor>();
            TaskCategories = new ObservableCollection<string>();

            // Create grouped view for tasks
            _filteredTasksView = CollectionViewSource.GetDefaultView(FilteredTasks);
            _filteredTasksView.GroupDescriptions.Add(new PropertyGroupDescription("LSW_Category"));

            RefreshCommand                  = new AsyncRelayCommand(RefreshDataAsync);
            ToggleLoadableTasksPanelCommand  = new RelayCommand(_ => IsLoadableTasksPanelOpen = !IsLoadableTasksPanelOpen);
            CompleteTaskCommand              = new AsyncRelayCommand<LSW_Checklist>(CompleteTaskAsync);
            MarkIncompleteCommand            = new AsyncRelayCommand<LSW_Checklist>(MarkTaskIncompleteAsync);
            AddLoadableTaskCommand           = new AsyncRelayCommand<LSW_TaskTemplates>(AddLoadableTaskAsync);
            AssignTaskToSupervisorCommand    = new AsyncRelayCommand(AssignTaskToSupervisorAsync);
            ShowDashboardCommand             = new RelayCommand(_ => SelectedView = "Dashboard");
            ShowTasksCommand                 = new RelayCommand(_ => SelectedView = "Tasks");
            ShowManagementCommand            = new RelayCommand(_ => SelectedView = "Management");
            ShowAnalyticsCommand             = new RelayCommand(_ => SelectedView = "Analytics");
            LoadDailyTasksCommand            = new AsyncRelayCommand(LoadDailyTasksAsync);
            ShowCustomTaskDialogCommand      = new AsyncRelayCommand(ShowCustomTaskDialogAsync);
            AddTaskTemplateCommand           = new AsyncRelayCommand(ShowAddTaskTemplateDialogAsync);
            EditTaskTemplateCommand          = new AsyncRelayCommand<LSW_TaskTemplates>(ShowEditTaskTemplateDialogAsync);
            DeleteTaskTemplateCommand        = new AsyncRelayCommand<LSW_TaskTemplates>(DeleteTaskTemplateAsync);
            AddSupervisorCommand             = new AsyncRelayCommand(ShowAddSupervisorDialogAsync);
            EditSupervisorCommand            = new AsyncRelayCommand<LSW_Supervisor>(ShowEditSupervisorDialogAsync);
            DeleteSupervisorCommand          = new AsyncRelayCommand<LSW_Supervisor>(DeleteSupervisorAsync);
            ExportAnalyticsToExcelCommand    = new AsyncRelayCommand(ExportAnalyticsToExcelAsync);
            ExportAnalyticsToPdfCommand      = new AsyncRelayCommand(ExportAnalyticsToPdfAsync);
        }

        private readonly ICollectionView _filteredTasksView;

        public ObservableCollection<LSW_Checklist> Tasks { get; }
        public ObservableCollection<LSW_Checklist> FilteredTasks { get; }
        public ObservableCollection<LSW_TaskTemplates> LoadableTaskTemplates { get; }
        public ObservableCollection<LSW_TaskTemplates> FilteredLoadableTaskTemplates { get; }
        public ObservableCollection<LSW_TaskTemplates> AllTaskTemplates { get; }
        public ObservableCollection<LSW_Supervisor> Supervisors { get; }
        public ObservableCollection<string> TaskCategories { get; }

        private int _todayCompletedCount;
        public int TodayCompletedCount
        {
            get => _todayCompletedCount;
            set => SetProperty(ref _todayCompletedCount, value);
        }

        private int _todayTotalCount;
        public int TodayTotalCount
        {
            get => _todayTotalCount;
            set => SetProperty(ref _todayTotalCount, value);
        }

        public string CurrentUserEmail
        {
            get => _currentUserEmail;
            set => SetProperty(ref _currentUserEmail, value);
        }

        public string StatusFilter
        {
            get => _statusFilter;
            set
            {
                if (SetProperty(ref _statusFilter, value))
                {
                    ApplyTaskFilter();
                }
            }
        }

        public string DashboardDateFilter
        {
            get => _dashboardDateFilter;
            set
            {
                if (SetProperty(ref _dashboardDateFilter, value))
                {
                    _ = RefreshDashboardAsync();
                }
            }
        }

        public string CategoryFilter
        {
            get => _categoryFilter;
            set
            {
                if (SetProperty(ref _categoryFilter, value))
                {
                    ApplyLoadableTaskFilter();
                }
            }
        }

        public bool IsLoadableTasksPanelOpen
        {
            get => _isLoadableTasksPanelOpen;
            set => SetProperty(ref _isLoadableTasksPanelOpen, value);
        }

        public bool IsLoadingDailyTasks
        {
            get => _isLoadingDailyTasks;
            set => SetProperty(ref _isLoadingDailyTasks, value);
        }

        public bool IsManager
        {
            get => _isManager;
            set => SetProperty(ref _isManager, value);
        }

        public bool IsAdmin
        {
            get => _isAdmin;
            set
            {
                if (SetProperty(ref _isAdmin, value))
                    OnPropertyChanged(nameof(IsManagementView));
            }
        }

        public string SelectedView
        {
            get => _selectedView;
            set
            {
                if (SetProperty(ref _selectedView, value))
                {
                    OnPropertyChanged(nameof(IsTasksView));
                    OnPropertyChanged(nameof(IsDashboardView));
                    OnPropertyChanged(nameof(IsManagementView));
                    OnPropertyChanged(nameof(IsAnalyticsView));

                    // Guard: non-admins cannot land on Management
                    if (value == "Management" && !IsAdmin)
                    {
                        _selectedView = "Tasks";
                        return;
                    }

                    // Load analytics when view is activated
                    if (value == "Analytics")
                    {
                        _ = RefreshManagerAnalyticsAsync();
                    }
                }
            }
        }

        public bool IsTasksView => SelectedView == "Tasks";
        public bool IsDashboardView => SelectedView == "Dashboard";
        public bool IsManagementView => SelectedView == "Management" && IsAdmin;
        public bool IsAnalyticsView => SelectedView == "Analytics";

        private DashboardMetrics _dashboardMetrics = new();
        public DashboardMetrics DashboardMetrics
        {
            get => _dashboardMetrics;
            set => SetProperty(ref _dashboardMetrics, value);
        }
        
        private ManagerAnalytics _managerAnalytics = new();
        public ManagerAnalytics ManagerAnalytics
        {
            get => _managerAnalytics;
            set
            {
                if (SetProperty(ref _managerAnalytics, value))
                    RebuildTrendChart();
            }
        }

        private ISeries[] _trendSeries = Array.Empty<ISeries>();
        public ISeries[] TrendSeries
        {
            get => _trendSeries;
            set => SetProperty(ref _trendSeries, value);
        }

        private Axis[] _trendXAxes = Array.Empty<Axis>();
        public Axis[] TrendXAxes
        {
            get => _trendXAxes;
            set => SetProperty(ref _trendXAxes, value);
        }

        private void RebuildTrendChart()
        {
            var trend = _managerAnalytics.IncompletionTrend;

            // Use DateTimePoint so LiveCharts knows the X axis is date-based.
            // The chart will then naturally label each point with its date.
            var points = trend
                .Select(d => new DateTimePoint(d.Date, d.Count))
                .ToArray();

            TrendSeries = new ISeries[]
            {
                new LineSeries<DateTimePoint>
                {
                    Values = points,
                    Name = "Incomplete Tasks",
                    Stroke = new SolidColorPaint(new SKColor(0xEF, 0x53, 0x50)) { StrokeThickness = 3 },
                    Fill = new LinearGradientPaint(
                        new SKColor(0xEF, 0x53, 0x50, 0x55),
                        new SKColor(0xEF, 0x53, 0x50, 0x00),
                        new SKPoint(0.5f, 0f),
                        new SKPoint(0.5f, 1f)),
                    GeometrySize = 10,
                    GeometryStroke = new SolidColorPaint(new SKColor(0xEF, 0x53, 0x50)) { StrokeThickness = 3 },
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    LineSmoothness = 0.5,
                    Mapping = (point, index) => new LiveChartsCore.Kernel.Coordinate(
                        point.DateTime.Ticks,
                        point.Value ?? 0)
                }
            };

            // One tick per day using TimeSpan.FromDays(1).Ticks as the unit width.
            // Labeler converts the raw tick value back to a readable date string.
            var unitTicks = TimeSpan.FromDays(1).Ticks;
            TrendXAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value =>
                    {
                        var ticks = (long)value;
                        if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
                            return string.Empty;
                        return new DateTime(ticks).ToString("MMM dd");
                    },
                    UnitWidth = unitTicks,
                    MinStep = unitTicks,
                    LabelsRotation = -35,
                    TextSize = 11,
                    // Reserve enough bottom padding so rotated labels are never clipped
                    Padding = new LiveChartsCore.Drawing.Padding(0, 0, 0, 20)
                }
            };
        }
        
        private string _analyticsDateFilter = "Last 30 Days";
        public string AnalyticsDateFilter
        {
            get => _analyticsDateFilter;
            set
            {
                if (SetProperty(ref _analyticsDateFilter, value))
                {
                    _ = RefreshManagerAnalyticsAsync();
                }
            }
        }

        private string _analyticsManagerFilter = "All Managers";
        public string AnalyticsManagerFilter
        {
            get => _analyticsManagerFilter;
            set
            {
                if (SetProperty(ref _analyticsManagerFilter, value))
                {
                    _ = RefreshManagerAnalyticsAsync();
                }
            }
        }

        private string _analyticsSupervisorFilter = "All Supervisors";
        public string AnalyticsSupervisorFilter
        {
            get => _analyticsSupervisorFilter;
            set
            {
                if (SetProperty(ref _analyticsSupervisorFilter, value))
                {
                    _ = RefreshManagerAnalyticsAsync();
                }
            }
        }

        public ICommand RefreshCommand { get; }
        public ICommand CompleteTaskCommand { get; }
        public ICommand MarkIncompleteCommand { get; }
        public ICommand AddLoadableTaskCommand { get; }
        public ICommand ToggleLoadableTasksPanelCommand { get; }
        public ICommand AssignTaskToSupervisorCommand { get; }
        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowTasksCommand { get; }
        public ICommand ShowManagementCommand { get; }
        public ICommand ShowAnalyticsCommand { get; }
        public ICommand LoadDailyTasksCommand { get; }
        public ICommand ShowCustomTaskDialogCommand { get; }
        public ICommand AddTaskTemplateCommand { get; }
        public ICommand EditTaskTemplateCommand { get; }
        public ICommand DeleteTaskTemplateCommand { get; }
        public ICommand AddSupervisorCommand { get; }
        public ICommand EditSupervisorCommand { get; }
        public ICommand DeleteSupervisorCommand { get; }
        public ICommand ExportAnalyticsToExcelCommand { get; }
        public ICommand ExportAnalyticsToPdfCommand { get; }

        public async Task InitializeAsync(string userEmail)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[MainViewModel] Initializing with user: {userEmail}");
                
                CurrentUserEmail = userEmail;
                
                System.Diagnostics.Debug.WriteLine("[MainViewModel] Getting supervisor details...");
                _currentUser = await _supervisorService.GetSupervisorByEmailAsync(userEmail);
                System.Diagnostics.Debug.WriteLine($"[MainViewModel] Supervisor: {_currentUser?.LSW_SupervisorName ?? "null"}");
                
                System.Diagnostics.Debug.WriteLine("[MainViewModel] Checking manager status...");
                IsManager = await _supervisorService.IsManagerAsync(userEmail);
                System.Diagnostics.Debug.WriteLine($"[MainViewModel] IsManager: {IsManager}");

                System.Diagnostics.Debug.WriteLine("[MainViewModel] Checking admin status...");
                IsAdmin = await _supervisorService.IsAdminAsync(userEmail);
                System.Diagnostics.Debug.WriteLine($"[MainViewModel] IsAdmin: {IsAdmin}");

                System.Diagnostics.Debug.WriteLine("[MainViewModel] Refreshing data...");
                await RefreshDataAsync();
                System.Diagnostics.Debug.WriteLine("[MainViewModel] Initialization complete!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] MainViewModel.InitializeAsync: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Failed to initialize application: {ex.Message}", ex);
            }
        }

        private async Task RefreshDataAsync()
        {
            // If a refresh is already queued or running, just mark pending and return.
            // The running refresh will pick up the flag and do one more pass.
            if (!await _refreshLock.WaitAsync(0))
            {
                _refreshPending = true;
                return;
            }

            try
            {
                do
                {
                    _refreshPending = false;   // clear before fetching so any write during
                                               // fetch sets it again and we loop once more

                    System.Diagnostics.Debug.WriteLine("[MainViewModel] Starting RefreshDataAsync...");

                    var tasks         = await _taskService.GetTasksForSupervisorAsync(CurrentUserEmail);
                    var loadableTasks = await _taskService.GetLoadableTasksAsync();
                    var allTasks      = await _taskService.GetAllTaskTemplatesAsync();
                    var supervisors   = await _supervisorService.GetAllSupervisorsAsync();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Tasks.Clear();
                        foreach (var t in tasks) Tasks.Add(t);
                        ApplyTaskFilter();

                        LoadableTaskTemplates.Clear();
                        foreach (var t in loadableTasks) LoadableTaskTemplates.Add(t);

                        TaskCategories.Clear();
                        TaskCategories.Add("All Categories");
                        foreach (var c in LoadableTaskTemplates
                            .Where(t => !string.IsNullOrWhiteSpace(t.LSW_Category))
                            .Select(t => t.LSW_Category).Distinct().OrderBy(c => c))
                            TaskCategories.Add(c!);
                        ApplyLoadableTaskFilter();

                        AllTaskTemplates.Clear();
                        foreach (var t in allTasks) AllTaskTemplates.Add(t);

                        Supervisors.Clear();
                        foreach (var s in supervisors) Supervisors.Add(s);
                    });

                    await RefreshDashboardAsync();

                } while (_refreshPending);   // loop if a write snuck in during fetch
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] MainViewModel.RefreshDataAsync: {ex.Message}");
                Application.Current.Dispatcher.Invoke(() =>
                    Views.NotificationWindow.Show("Error Loading Data", ex.Message,
                        Views.NotificationWindow.NotificationType.Error, 5));
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        private async Task RefreshDashboardAsync()
        {
            try
            {
                DateTime? startDate = null;
                DateTime? endDate = DateTime.Now;

                switch (DashboardDateFilter)
                {
                    case "Today":
                        startDate = DateTime.Today;
                        endDate = DateTime.Today.AddDays(1);
                        break;
                    case "This Week":
                        startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                        break;
                    case "This Month":
                        startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        break;
                    case "This Quarter":
                        var quarter = (DateTime.Today.Month - 1) / 3;
                        startDate = new DateTime(DateTime.Today.Year, quarter * 3 + 1, 1);
                        break;
                    case "This Year":
                        startDate = new DateTime(DateTime.Today.Year, 1, 1);
                        break;
                    case "All Time":
                        startDate = null;
                        endDate = null;
                        break;
                }

                DashboardMetrics = await _dashboardService.GetSupervisorMetricsAsync(CurrentUserEmail, startDate, endDate);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] RefreshDashboardAsync: {ex.Message}");
            }
        }
        
        private async Task RefreshManagerAnalyticsAsync()
        {
            await _refreshLock.WaitAsync();
            try
            {
                DateTime? startDate = null;
                DateTime? endDate = DateTime.Now;

                switch (AnalyticsDateFilter)
                {
                    case "Today":
                        startDate = DateTime.Today;
                        break;
                    case "Last 7 Days":
                        startDate = DateTime.Today.AddDays(-7);
                        break;
                    case "Last 30 Days":
                        startDate = DateTime.Today.AddDays(-30);
                        break;
                    case "Last 90 Days":
                        startDate = DateTime.Today.AddDays(-90);
                        break;
                    case "This Month":
                        startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        break;
                    case "Last Month":
                        var lastMonth = DateTime.Today.AddMonths(-1);
                        startDate = new DateTime(lastMonth.Year, lastMonth.Month, 1);
                        endDate = startDate.Value.AddMonths(1).AddDays(-1);
                        break;
                    case "This Year":
                        startDate = new DateTime(DateTime.Today.Year, 1, 1);
                        break;
                    case "All Time":
                        startDate = null;
                        endDate = null;
                        break;
                }

                // Determine manager and supervisor filters
                string? managerEmail = null;
                string? supervisorName = null;
                
                if (AnalyticsSupervisorFilter != "All Supervisors" && !string.IsNullOrEmpty(AnalyticsSupervisorFilter))
                {
                    supervisorName = AnalyticsSupervisorFilter;
                }
                else if (AnalyticsManagerFilter != "All Managers" && !string.IsNullOrEmpty(AnalyticsManagerFilter))
                {
                    managerEmail = AnalyticsManagerFilter;
                }

                // Get filtered analytics data from service
                ManagerAnalytics = await _dashboardService.GetManagerAnalyticsAsync(startDate, endDate, managerEmail, supervisorName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] RefreshManagerAnalyticsAsync: {ex.Message}");
                Views.NotificationWindow.Show("Error", $"Failed to load analytics: {ex.Message}", 
                    Views.NotificationWindow.NotificationType.Error, 5);
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        private void ApplyTaskFilter()
        {
            FilteredTasks.Clear();
            
            // Filter to show only today's tasks
            var today = DateTime.Today;
            IEnumerable<LSW_Checklist> todayTasks = Tasks.Where(t => t.LSW_Date.HasValue && t.LSW_Date.Value.Date == today);
            
            // Calculate today's completed count and total count
            TodayCompletedCount = todayTasks.Count(t => t.LSW_IsCompleted == "Yes");
            TodayTotalCount = todayTasks.Count();
            
            IEnumerable<LSW_Checklist> filtered = todayTasks;
            
            if (StatusFilter != "All Tasks")
            {
                filtered = StatusFilter switch
                {
                    "Pending" => filtered.Where(t => t.LSW_IsCompleted == "Pending"),
                    "Completed" => filtered.Where(t => t.LSW_IsCompleted == "Yes"),
                    "Incomplete" => filtered.Where(t => t.LSW_IsCompleted == "No"),
                    _ => filtered
                };
            }
            
            foreach (var task in filtered)
            {
                FilteredTasks.Add(task);
            }
        }

        private void ApplyLoadableTaskFilter()
        {
            FilteredLoadableTaskTemplates.Clear();
            
            IEnumerable<LSW_TaskTemplates> filtered = LoadableTaskTemplates;
            
            if (CategoryFilter != "All Categories")
            {
                filtered = filtered.Where(t => t.LSW_Category == CategoryFilter);
            }
            
            foreach (var task in filtered)
            {
                FilteredLoadableTaskTemplates.Add(task);
            }
        }

        private async Task CompleteTaskAsync(LSW_Checklist? task)
        {
            if (task == null) return;

            // Acquire with a 30s timeout so a hung DB call never freezes the button permanently.
            if (!await _writeLock.WaitAsync(TimeSpan.FromSeconds(30)))
            {
                Views.NotificationWindow.Show("Busy", "Another operation is in progress. Please try again.",
                    Views.NotificationWindow.NotificationType.Warning, 3);
                return;
            }

            string taskName = task.TaskName ?? string.Empty;
            try
            {
                await _taskService.CompleteTaskAsync(task.LSW_ChecklistID, string.Empty);
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show("Error", $"Failed to complete task: {ex.Message}",
                    Views.NotificationWindow.NotificationType.Error, 5);
                return;
            }
            finally
            {
                _writeLock.Release();
            }

            // Refresh first so the card colour updates, THEN show the notification.
            await RefreshDataAsync();
            Views.NotificationWindow.Show("Task Completed", $"{taskName} marked complete",
                Views.NotificationWindow.NotificationType.Success);
        }

        private async Task MarkTaskIncompleteAsync(LSW_Checklist? task)
        {
            if (task == null) return;

            var dialog = new Views.IncompleteTaskDialog();
            if (dialog.ShowDialog() != true) return;

            if (!await _writeLock.WaitAsync(TimeSpan.FromSeconds(30)))
            {
                Views.NotificationWindow.Show("Busy", "Another operation is in progress. Please try again.",
                    Views.NotificationWindow.NotificationType.Warning, 3);
                return;
            }

            string taskName = task.TaskName ?? string.Empty;
            try
            {
                await _taskService.MarkTaskIncompleteAsync(task.LSW_ChecklistID, dialog.Reason, dialog.Comments);
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show("Error", $"Failed to mark task incomplete: {ex.Message}",
                    Views.NotificationWindow.NotificationType.Error, 5);
                return;
            }
            finally
            {
                _writeLock.Release();
            }

            await RefreshDataAsync();
            Views.NotificationWindow.Show("Task Incomplete", $"{taskName} marked incomplete",
                Views.NotificationWindow.NotificationType.Warning);
        }

        private async Task AddLoadableTaskAsync(LSW_TaskTemplates? task)
        {
            if (task == null) return;

            try
            {
                await _taskService.AssignTaskToSupervisorAsync(task.LSW_TaskID, CurrentUserEmail, CurrentUserEmail);
                await RefreshDataAsync();
                IsLoadableTasksPanelOpen = false;
                Views.NotificationWindow.Show("Task Added", $"{task.TaskName} added successfully", Views.NotificationWindow.NotificationType.Success);
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show("Error", $"Failed to add task: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
            }
        }

        private async Task AssignTaskToSupervisorAsync()
        {
            var dialog = new Views.AssignTaskDialog(AllTaskTemplates.ToList(), Supervisors.ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var selectedTasks = dialog.SelectedTasks;
                    var selectedSupervisors = dialog.SelectedSupervisors;
                    
                    int successCount = 0;
                    int failCount = 0;
                    
                    // Bulk assignment
                    foreach (var task in selectedTasks)
                    {
                        foreach (var supervisor in selectedSupervisors)
                        {
                            try
                            {
                                await _taskService.AssignTaskToSupervisorAsync(
                                    task.LSW_TaskID,
                                    supervisor.Title,
                                    CurrentUserEmail);
                                successCount++;
                            }
                            catch
                            {
                                failCount++;
                            }
                        }
                    }
                    
                    await RefreshDataAsync();
                    
                    if (failCount == 0)
                    {
                        Views.NotificationWindow.Show(
                            "Tasks Assigned", 
                            $"Assigned {successCount} task(s) to {selectedSupervisors.Count} supervisor(s)", 
                            Views.NotificationWindow.NotificationType.Success);
                    }
                    else
                    {
                        Views.NotificationWindow.Show(
                            "Partial Success", 
                            $"{successCount} assigned, {failCount} failed", 
                            Views.NotificationWindow.NotificationType.Warning, 5);
                    }
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to assign tasks: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task LoadDailyTasksAsync()
        {
            if (IsLoadingDailyTasks) return; // Prevent multiple clicks

            try
            {
                IsLoadingDailyTasks = true;
                
                var result = await _taskService.LoadDailyTasksForSupervisorAsync(CurrentUserEmail, DateTime.Today);
                
                if (result.success)
                {
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Tasks Loaded", "Daily tasks added successfully", Views.NotificationWindow.NotificationType.Success);
                }
                else
                {
                    // Check if tasks already exist
                    if (result.message.Contains("already loaded"))
                    {
                        Views.NotificationWindow.Show("Tasks Already Loaded", result.message, Views.NotificationWindow.NotificationType.Info, 5);
                    }
                    else
                    {
                        Views.NotificationWindow.Show("Notice", result.message, Views.NotificationWindow.NotificationType.Warning, 4);
                    }
                }
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show("Error", $"Failed to load daily tasks: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
            }
            finally
            {
                IsLoadingDailyTasks = false;
            }
        }

        private async Task ShowAddTaskTemplateDialogAsync()
        {
            var dialog = new Views.TaskTemplateDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _taskService.AddTaskTemplateAsync(dialog.TaskTemplate);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Template Added", "Template created successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to add template: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task ShowEditTaskTemplateDialogAsync(LSW_TaskTemplates? task)
        {
            if (task == null) return;

            var dialog = new Views.TaskTemplateDialog(task);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _taskService.UpdateTaskTemplateAsync(dialog.TaskTemplate);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Template Updated", "Template updated successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to update template: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task DeleteTaskTemplateAsync(LSW_TaskTemplates? task)
        {
            if (task == null) return;

            var result = MessageBox.Show(
                "Are you sure you want to delete this task template?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _taskService.DeleteTaskTemplateAsync(task.LSW_TaskID);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Template Deleted", "Template removed successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to delete template: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task ShowAddSupervisorDialogAsync()
        {
            var dialog = new Views.SupervisorDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _supervisorService.AddSupervisorAsync(dialog.Supervisor);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Supervisor Added", "Supervisor added successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to add supervisor: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task ShowEditSupervisorDialogAsync(LSW_Supervisor? supervisor)
        {
            if (supervisor == null) return;

            var dialog = new Views.SupervisorDialog(supervisor);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _supervisorService.UpdateSupervisorAsync(dialog.Supervisor);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Supervisor Updated", "Supervisor updated successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to update supervisor: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task DeleteSupervisorAsync(LSW_Supervisor? supervisor)
        {
            if (supervisor == null) return;

            var result = MessageBox.Show(
                "Are you sure you want to delete this supervisor?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _supervisorService.DeleteSupervisorAsync(supervisor.LSW_SupervisorID);
                    await RefreshDataAsync();
                    Views.NotificationWindow.Show("Supervisor Deleted", "Supervisor removed successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to delete supervisor: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }

        private async Task ExportAnalyticsToExcelAsync()
        {
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Export Analytics to Excel",
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Analytics_{AnalyticsDateFilter.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                };

                if (dialog.ShowDialog() != true) return;

                await Task.Run(() =>
                {
                    using var workbook = new XLWorkbook();

                    // ?? Sheet 1 – Overview ????????????????????????????????????????????
                    var overview = workbook.Worksheets.Add("Overview");
                    overview.Cell(1, 1).Value = "Compass Task Manager – Analytics Export";
                    overview.Cell(1, 1).Style.Font.Bold = true;
                    overview.Cell(1, 1).Style.Font.FontSize = 16;
                    overview.Range(1, 1, 1, 4).Merge();

                    overview.Cell(2, 1).Value = "Generated:";
                    overview.Cell(2, 2).Value = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");
                    overview.Cell(3, 1).Value = "Period:";
                    overview.Cell(3, 2).Value = AnalyticsDateFilter;
                    overview.Cell(4, 1).Value = "Manager Filter:";
                    overview.Cell(4, 2).Value = AnalyticsManagerFilter;
                    overview.Cell(5, 1).Value = "Supervisor Filter:";
                    overview.Cell(5, 2).Value = AnalyticsSupervisorFilter;

                    overview.Cell(7, 1).Value = "Metric";
                    overview.Cell(7, 2).Value = "Value";
                    StyleHeader(overview.Range(7, 1, 7, 2));

                    overview.Cell(8, 1).Value = "Active Supervisors";
                    overview.Cell(8, 2).Value = ManagerAnalytics.ActiveSupervisors;
                    overview.Cell(9, 1).Value = "Total Incomplete Tasks";
                    overview.Cell(9, 2).Value = ManagerAnalytics.TotalIncomplete;
                    overview.Cell(10, 1).Value = "Completion Rate";
                    overview.Cell(10, 2).Value = $"{ManagerAnalytics.OverallCompletionRate:F1}%";
                    overview.Cell(11, 1).Value = "Incomplete Rate";
                    overview.Cell(11, 2).Value = $"{ManagerAnalytics.IncompleteRate:F1}%";
                    overview.Cell(12, 1).Value = "Average Incomplete / Day";
                    overview.Cell(12, 2).Value = $"{ManagerAnalytics.AverageIncompletePerDay:F1}";
                    overview.Cell(13, 1).Value = "Peak Incomplete (single day)";
                    overview.Cell(13, 2).Value = ManagerAnalytics.PeakIncompleteCount;
                    overview.Cell(14, 1).Value = "Lowest Incomplete (single day)";
                    overview.Cell(14, 2).Value = ManagerAnalytics.LowestIncompleteCount;

                    overview.Columns().AdjustToContents();

                    // ?? Sheet 2 – Incomplete Trend ????????????????????????????????????
                    var trend = workbook.Worksheets.Add("Incomplete Trend");
                    trend.Cell(1, 1).Value = "Date";
                    trend.Cell(1, 2).Value = "Incomplete Tasks";
                    trend.Cell(1, 3).Value = "Percentage";
                    StyleHeader(trend.Range(1, 1, 1, 3));

                    int row = 2;
                    foreach (var d in ManagerAnalytics.IncompletionTrend)
                    {
                        trend.Cell(row, 1).Value = d.Date.ToString("MMM dd, yyyy");
                        trend.Cell(row, 2).Value = d.Count;
                        trend.Cell(row, 3).Value = $"{d.Percentage:F1}%";
                        row++;
                    }
                    trend.Columns().AdjustToContents();

                    // ?? Sheet 3 – Category Breakdown ?????????????????????????????????
                    var categories = workbook.Worksheets.Add("By Category");
                    categories.Cell(1, 1).Value = "Category";
                    categories.Cell(1, 2).Value = "Total Tasks";
                    categories.Cell(1, 3).Value = "Incomplete Tasks";
                    categories.Cell(1, 4).Value = "Incomplete Rate";
                    StyleHeader(categories.Range(1, 1, 1, 4));

                    row = 2;
                    foreach (var c in ManagerAnalytics.IncompleteByCategory)
                    {
                        categories.Cell(row, 1).Value = c.Category;
                        categories.Cell(row, 2).Value = c.TotalTasks;
                        categories.Cell(row, 3).Value = c.IncompleteTasks;
                        categories.Cell(row, 4).Value = $"{c.IncompleteRate:F1}%";
                        row++;
                    }
                    categories.Columns().AdjustToContents();

                    // ?? Sheet 4 – Top Reasons ?????????????????????????????????????????
                    var reasons = workbook.Worksheets.Add("Top Reasons");
                    reasons.Cell(1, 1).Value = "Reason";
                    reasons.Cell(1, 2).Value = "Count";
                    reasons.Cell(1, 3).Value = "Percentage";
                    StyleHeader(reasons.Range(1, 1, 1, 3));

                    row = 2;
                    foreach (var r in ManagerAnalytics.TopIncompleteReasons)
                    {
                        reasons.Cell(row, 1).Value = r.Reason;
                        reasons.Cell(row, 2).Value = r.Count;
                        reasons.Cell(row, 3).Value = $"{r.Percentage:F1}%";
                        row++;
                    }
                    reasons.Columns().AdjustToContents();

                    // ?? Sheet 5 – Supervisor Rankings ?????????????????????????????????
                    var rankings = workbook.Worksheets.Add("Supervisor Rankings");
                    rankings.Cell(1, 1).Value = "Supervisor";
                    rankings.Cell(1, 2).Value = "Email";
                    rankings.Cell(1, 3).Value = "Total Tasks";
                    rankings.Cell(1, 4).Value = "Completed";
                    rankings.Cell(1, 5).Value = "Incomplete";
                    rankings.Cell(1, 6).Value = "Completion Rate";
                    rankings.Cell(1, 7).Value = "Performance Level";
                    StyleHeader(rankings.Range(1, 1, 1, 7));

                    row = 2;
                    foreach (var s in ManagerAnalytics.SupervisorRankings)
                    {
                        rankings.Cell(row, 1).Value = s.SupervisorName;
                        rankings.Cell(row, 2).Value = s.SupervisorEmail;
                        rankings.Cell(row, 3).Value = s.TotalTasks;
                        rankings.Cell(row, 4).Value = s.CompletedTasks;
                        rankings.Cell(row, 5).Value = s.IncompleteTasks;
                        rankings.Cell(row, 6).Value = $"{s.CompletionRate:F1}%";
                        rankings.Cell(row, 7).Value = s.PerformanceLevel;
                        row++;
                    }
                    rankings.Columns().AdjustToContents();

                    // ?? Sheet 6 – Raw Data ?????????????????????????????????????????????????
                    var raw = workbook.Worksheets.Add("Raw Data");
                    raw.Cell(1, 1).Value  = "Checklist ID";
                    raw.Cell(1, 2).Value  = "Task Name";
                    raw.Cell(1, 3).Value  = "Category";
                    raw.Cell(1, 4).Value  = "Task Type";
                    raw.Cell(1, 5).Value  = "Supervisor";
                    raw.Cell(1, 6).Value  = "Supervisor Email";
                    raw.Cell(1, 7).Value  = "Date Assigned";
                    raw.Cell(1, 8).Value  = "Status";
                    raw.Cell(1, 9).Value  = "Completed At";
                    raw.Cell(1, 10).Value = "Priority";
                    raw.Cell(1, 11).Value = "Incomplete Reason";
                    raw.Cell(1, 12).Value = "Comments";
                    StyleHeader(raw.Range(1, 1, 1, 12));

                    row = 2;
                    foreach (var t in ManagerAnalytics.RawTasksData)
                    {
                        raw.Cell(row, 1).Value  = t.ChecklistId;
                        raw.Cell(row, 2).Value  = t.TaskName;
                        raw.Cell(row, 3).Value  = t.Category;
                        raw.Cell(row, 4).Value  = t.TaskType;
                        raw.Cell(row, 5).Value  = t.SupervisorName;
                        raw.Cell(row, 6).Value  = t.SupervisorEmail;
                        raw.Cell(row, 7).Value  = t.DateAssigned.HasValue
                            ? t.DateAssigned.Value.ToString("MMM dd, yyyy") : string.Empty;
                        raw.Cell(row, 8).Value  = t.Status;
                        raw.Cell(row, 9).Value  = t.CompletedAt.HasValue
                            ? t.CompletedAt.Value.ToString("MMM dd, yyyy hh:mm tt") : string.Empty;
                        raw.Cell(row, 10).Value = t.Priority;
                        raw.Cell(row, 11).Value = t.IncompleteReason;
                        raw.Cell(row, 12).Value = t.Comments;

                        // Highlight incomplete rows in light red for quick scanning
                        if (t.Status == "No")
                        {
                            raw.Range(row, 1, row, 12).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF0F0");
                            raw.Cell(row, 8).Style.Font.FontColor = XLColor.FromHtml("#C62828");
                            raw.Cell(row, 8).Style.Font.Bold = true;
                        }

                        // Wrap text in Comments column so long notes are readable
                        raw.Cell(row, 12).Style.Alignment.WrapText = true;

                        row++;
                    }

                    // Fix column widths – let most auto-size, but cap Comments
                    raw.Columns(1, 11).AdjustToContents();
                    raw.Column(12).Width = 50;    // Comments column fixed width

                    workbook.SaveAs(dialog.FileName);
                });

                Views.NotificationWindow.Show(
                    "Export Successful",
                    $"Analytics exported to {Path.GetFileName(dialog.FileName)}",
                    Views.NotificationWindow.NotificationType.Success, 5);
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show(
                    "Export Failed",
                    $"Could not export analytics: {ex.Message}",
                    Views.NotificationWindow.NotificationType.Error, 5);
            }
        }

        private async Task ExportAnalyticsToPdfAsync()
        {
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Export Analytics to PDF",
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"Analytics_{AnalyticsDateFilter.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                };

                if (dialog.ShowDialog() != true) return;

                var analytics = ManagerAnalytics;
                var dateFilter = AnalyticsDateFilter;
                var managerFilter = AnalyticsManagerFilter;
                var supervisorFilter = AnalyticsSupervisorFilter;
                var generatedAt = DateTime.Now;

                await Task.Run(() =>
                {
                    QuestPDF.Settings.License = LicenseType.Community;

                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4.Landscape());
                            page.Margin(1.5f, Unit.Centimetre);
                            page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Segoe UI"));

                            // ── Header ──────────────────────────────────────────────
                            page.Header().Column(col =>
                            {
                                col.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(inner =>
                                    {
                                        inner.Item().Text("📊 Team Performance Analytics")
                                            .FontSize(18).Bold().FontColor(Color.FromHex("#5C6BC0"));
                                        inner.Item().Text($"Period: {dateFilter}  |  Manager: {managerFilter}  |  Supervisor: {supervisorFilter}")
                                            .FontSize(9).FontColor(Color.FromHex("#757575"));
                                    });
                                    row.ConstantItem(160).AlignRight().Column(inner =>
                                    {
                                        inner.Item().Text("Compass Task Manager")
                                            .FontSize(10).Bold().FontColor(Color.FromHex("#5C6BC0"));
                                        inner.Item().Text($"Generated: {generatedAt:MMM dd, yyyy hh:mm tt}")
                                            .FontSize(8).FontColor(Color.FromHex("#9E9E9E"));
                                    });
                                });
                                col.Item().PaddingTop(4).LineHorizontal(1.5f).LineColor(Color.FromHex("#5C6BC0"));
                                col.Item().Height(8);
                            });

                            // ── Footer ──────────────────────────────────────────────
                            page.Footer().AlignCenter()
                                .Text(x =>
                                {
                                    x.Span("Page ").FontSize(8).FontColor(Color.FromHex("#9E9E9E"));
                                    x.CurrentPageNumber().FontSize(8).FontColor(Color.FromHex("#9E9E9E"));
                                    x.Span(" of ").FontSize(8).FontColor(Color.FromHex("#9E9E9E"));
                                    x.TotalPages().FontSize(8).FontColor(Color.FromHex("#9E9E9E"));
                                });

                            // ── Content ─────────────────────────────────────────────
                            page.Content().Column(col =>
                            {
                                // Overview Metrics
                                col.Item().Text("Overview").FontSize(13).Bold().FontColor(Color.FromHex("#424242"));
                                col.Item().Height(6);
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                        c.RelativeColumn();
                                    });
                                    PdfMetricCell(table, "Active Supervisors", analytics.ActiveSupervisors.ToString(), "#5C6BC0");
                                    PdfMetricCell(table, "Total Incomplete", analytics.TotalIncomplete.ToString(), "#EF5350");
                                    PdfMetricCell(table, "Completion Rate", $"{analytics.OverallCompletionRate:F1}%", "#43A047");
                                    PdfMetricCell(table, "Incomplete Rate", $"{analytics.IncompleteRate:F1}%", "#FB8C00");
                                    PdfMetricCell(table, "Avg Incomplete/Day", $"{analytics.AverageIncompletePerDay:F1}", "#7E57C2");
                                    PdfMetricCell(table, "Peak Incomplete", analytics.PeakIncompleteCount.ToString(), "#E53935");
                                    PdfMetricCell(table, "Lowest Incomplete", analytics.LowestIncompleteCount.ToString(), "#00897B");
                                });

                                col.Item().Height(14);

                                // Two-column layout: Category Breakdown + Top Reasons
                                col.Item().Row(row =>
                                {
                                    // Category Breakdown
                                    row.RelativeItem().Column(inner =>
                                    {
                                        inner.Item().Text("Incomplete by Category").FontSize(11).Bold().FontColor(Color.FromHex("#424242"));
                                        inner.Item().Height(4);
                                        if (analytics.IncompleteByCategory.Count > 0)
                                        {
                                            inner.Item().Table(table =>
                                            {
                                                table.ColumnsDefinition(c =>
                                                {
                                                    c.RelativeColumn(3);
                                                    c.RelativeColumn(2);
                                                    c.RelativeColumn(2);
                                                    c.RelativeColumn(2);
                                                });
                                                PdfTableHeader(table, new[] { "Category", "Total", "Incomplete", "Rate" });
                                                foreach (var c in analytics.IncompleteByCategory)
                                                    PdfTableRow(table, new[] { c.Category, c.TotalTasks.ToString(), c.IncompleteTasks.ToString(), $"{c.IncompleteRate:F1}%" });
                                            });
                                        }
                                        else
                                        {
                                            inner.Item().Text("No data available.").FontColor(Color.FromHex("#9E9E9E"));
                                        }
                                    });

                                    row.ConstantItem(16);

                                    // Top Incomplete Reasons
                                    row.RelativeItem().Column(inner =>
                                    {
                                        inner.Item().Text("Top Incomplete Reasons").FontSize(11).Bold().FontColor(Color.FromHex("#424242"));
                                        inner.Item().Height(4);
                                        if (analytics.TopIncompleteReasons.Count > 0)
                                        {
                                            inner.Item().Table(table =>
                                            {
                                                table.ColumnsDefinition(c =>
                                                {
                                                    c.RelativeColumn(4);
                                                    c.RelativeColumn(2);
                                                    c.RelativeColumn(2);
                                                });
                                                PdfTableHeader(table, new[] { "Reason", "Count", "Pct" });
                                                foreach (var r in analytics.TopIncompleteReasons)
                                                    PdfTableRow(table, new[] { r.Reason, r.Count.ToString(), $"{r.Percentage:F1}%" });
                                            });
                                        }
                                        else
                                        {
                                            inner.Item().Text("No data available.").FontColor(Color.FromHex("#9E9E9E"));
                                        }
                                    });
                                });

                                col.Item().Height(14);

                                // Supervisor Rankings
                                if (analytics.SupervisorRankings.Count > 0)
                                {
                                    col.Item().Text("Supervisor Rankings").FontSize(11).Bold().FontColor(Color.FromHex("#424242"));
                                    col.Item().Height(4);
                                    col.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(c =>
                                        {
                                            c.RelativeColumn(3);
                                            c.RelativeColumn(4);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                        });
                                        PdfTableHeader(table, new[] { "Supervisor", "Email", "Total", "Completed", "Incomplete", "Rate", "Level" });
                                        foreach (var s in analytics.SupervisorRankings)
                                        {
                                            var levelColor = s.PerformanceLevel switch
                                            {
                                                "Excellent" => "#43A047",
                                                "Good" => "#FB8C00",
                                                _ => "#E53935"
                                            };
                                            PdfTableRowWithHighlight(table,
                                                new[] { s.SupervisorName, s.SupervisorEmail, s.TotalTasks.ToString(), s.CompletedTasks.ToString(), s.IncompleteTasks.ToString(), $"{s.CompletionRate:F1}%", s.PerformanceLevel },
                                                levelColor, 6);
                                        }
                                    });

                                    col.Item().Height(14);
                                }

                                // Incompletion Trend
                                if (analytics.IncompletionTrend.Count > 0)
                                {
                                    col.Item().Text("Incompletion Trend").FontSize(11).Bold().FontColor(Color.FromHex("#424242"));
                                    col.Item().Height(4);
                                    col.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(c =>
                                        {
                                            c.RelativeColumn(3);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                        });
                                        PdfTableHeader(table, new[] { "Date", "Incomplete Tasks", "Percentage" });
                                        foreach (var d in analytics.IncompletionTrend)
                                            PdfTableRow(table, new[] { d.Date.ToString("MMM dd, yyyy"), d.Count.ToString(), $"{d.Percentage:F1}%" });
                                    });
                                }
                            });
                        });
                    }).GeneratePdf(dialog.FileName);
                });

                Views.NotificationWindow.Show(
                    "Export Successful",
                    $"Analytics exported to {System.IO.Path.GetFileName(dialog.FileName)}",
                    Views.NotificationWindow.NotificationType.Success, 5);
            }
            catch (Exception ex)
            {
                Views.NotificationWindow.Show(
                    "Export Failed",
                    $"Could not export analytics to PDF: {ex.Message}",
                    Views.NotificationWindow.NotificationType.Error, 5);
            }
        }

        private static void PdfMetricCell(QuestPDF.Fluent.TableDescriptor table, string label, string value, string hexColor)
        {
            table.Cell().Border(0.5f).BorderColor(Color.FromHex("#E0E0E0")).Padding(6).Column(col =>
            {
                col.Item().Text(value).FontSize(16).Bold().FontColor(Color.FromHex(hexColor)).AlignCenter();
                col.Item().Text(label).FontSize(8).FontColor(Color.FromHex("#757575")).AlignCenter();
            });
        }

        private static void PdfTableHeader(QuestPDF.Fluent.TableDescriptor table, string[] headers)
        {
            foreach (var h in headers)
                table.Cell().Background(Color.FromHex("#5C6BC0")).Padding(5)
                    .Text(h).FontSize(8).Bold().FontColor(Colors.White);
        }

        private static void PdfTableRow(QuestPDF.Fluent.TableDescriptor table, string[] values)
        {
            foreach (var v in values)
                table.Cell().BorderBottom(0.5f).BorderColor(Color.FromHex("#EEEEEE")).Padding(4)
                    .Text(v).FontSize(8).FontColor(Color.FromHex("#424242"));
        }

        private static void PdfTableRowWithHighlight(QuestPDF.Fluent.TableDescriptor table, string[] values, string highlightHex, int highlightColumn)
        {
            for (int i = 0; i < values.Length; i++)
            {
                var cell = table.Cell().BorderBottom(0.5f).BorderColor(Color.FromHex("#EEEEEE")).Padding(4);
                if (i == highlightColumn)
                    cell.Text(values[i]).FontSize(8).Bold().FontColor(Color.FromHex(highlightHex));
                else
                    cell.Text(values[i]).FontSize(8).FontColor(Color.FromHex("#424242"));
            }
        }

        private static void StyleHeader(IXLRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.FontColor = XLColor.White;
            range.Style.Fill.BackgroundColor = XLColor.FromHtml("#5C6BC0");
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private async Task ShowCustomTaskDialogAsync()
        {
            var dialog = new Views.CustomTaskDialog(TaskCategories.ToList());
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await using var ctx = await _contextFactory.CreateDbContextAsync();

                    // Find "Other Task" template ID from the database
                    var otherTaskTemplate = await ctx.TaskTemplates
                        .FirstOrDefaultAsync(t => t.TaskName == "Other Task");

                    if (otherTaskTemplate == null)
                    {
                        Views.NotificationWindow.Show("Error", "Other Task template not found in the system. Please contact administrator.", Views.NotificationWindow.NotificationType.Error, 5);
                        return;
                    }

                    if (_currentUser == null)
                    {
                        Views.NotificationWindow.Show("Error", "Current supervisor not found. Please re-login or contact administrator.", Views.NotificationWindow.NotificationType.Error, 5);
                        return;
                    }

                    // Create a custom task directly in checklist using Other Task template ID
                    var checklist = new LSW_Checklist
                    {
                        LSW_TaskID = otherTaskTemplate.LSW_TaskID,
                        LSW_SupervisorID = _currentUser.LSW_SupervisorID,
                        TaskName = "Other Task",
                        TaskDescription = string.IsNullOrWhiteSpace(dialog.Description) ? dialog.Category : dialog.Description,
                        AssignedTo = CurrentUserEmail,
                        LSW_Date = DateTime.Today,
                        LSW_IsCompleted = "Pending",
                        LSW_TaskType = "Loadable",
                        LSW_Category = dialog.Category,
                        LSW_Priority = "Medium",
                        LSW_Comments = $"Custom task created by {CurrentUserEmail}"
                    };

                    ctx.Checklists.Add(checklist);
                    await ctx.SaveChangesAsync();

                    await RefreshDataAsync();
                    IsLoadableTasksPanelOpen = false;
                    Views.NotificationWindow.Show("Task Created", "Other Task added successfully", Views.NotificationWindow.NotificationType.Success);
                }
                catch (Exception ex)
                {
                    Views.NotificationWindow.Show("Error", $"Failed to create custom task: {ex.Message}", Views.NotificationWindow.NotificationType.Error, 5);
                }
            }
        }
    }
}
