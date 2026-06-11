using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WorkflowApplication.Services;
using WorkflowApplication.Models;
using System.Collections.ObjectModel;

namespace WorkflowApplication.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly UserService _userService;
    private readonly CaseService _caseService;
    private readonly MockEmailService _mockEmailService;

    [ObservableProperty]
    private string currentUserName = string.Empty;

    [ObservableProperty]
    private string currentUserRole = string.Empty;

    [ObservableProperty]
    private string selectedView = "Dashboard";

    [ObservableProperty]
    private ObservableCollection<Case> unassignedCases = new();

    [ObservableProperty]
    private ObservableCollection<Case> myCases = new();

    [ObservableProperty]
    private Case? selectedCase;

    [ObservableProperty]
    private string lastSyncStatus = "Ready to generate test emails";

    [ObservableProperty]
    private int unassignedCaseCount;

    [ObservableProperty]
    private int myCaseCount;

    [ObservableProperty]
    private bool isSidebarCollapsed = false;

    public MainViewModel(UserService userService, CaseService caseService, MockEmailService mockEmailService)
    {
        _userService = userService;
        _caseService = caseService;
        _mockEmailService = mockEmailService;

        if (_userService.CurrentUser != null)
        {
            CurrentUserName = _userService.CurrentUser.FullName;
            CurrentUserRole = _userService.CurrentUser.Role;
        }
    }

    [RelayCommand]
    private async Task LoadDashboardAsync()
    {
        SelectedView = "Dashboard";
        await RefreshDashboardDataAsync();
    }

    private async Task RefreshDashboardDataAsync()
    {
        try
        {
            // Load data without showing loading overlay for refresh
            var cases = await _caseService.GetUnassignedCasesAsync();
            UnassignedCases.Clear();
            foreach (var c in cases)
            {
                UnassignedCases.Add(c);
            }
            UnassignedCaseCount = UnassignedCases.Count;

            if (_userService.CurrentUser != null)
            {
                var myCasesList = await _caseService.GetCasesByUserAsync(_userService.CurrentUser.UserID);
                MyCases.Clear();
                foreach (var c in myCasesList)
                {
                    MyCases.Add(c);
                }
                MyCaseCount = MyCases.Count;
            }
        }
        catch (Exception ex)
        {
            SetError($"Failed to load dashboard data: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task LoadUnassignedCasesAsync()
    {
        await ExecuteAsync(async () =>
        {
            var cases = await _caseService.GetUnassignedCasesAsync();
            UnassignedCases.Clear();
            foreach (var c in cases)
            {
                UnassignedCases.Add(c);
            }
            UnassignedCaseCount = UnassignedCases.Count;
        }, "Loading unassigned cases...");
    }

    [RelayCommand]
    private async Task LoadMyCasesAsync()
    {
        await ExecuteAsync(async () =>
        {
            if (_userService.CurrentUser != null)
            {
                var cases = await _caseService.GetCasesByUserAsync(_userService.CurrentUser.UserID);
                MyCases.Clear();
                foreach (var c in cases)
                {
                    MyCases.Add(c);
                }
                MyCaseCount = MyCases.Count;
            }
        }, "Loading my cases...");
    }

    [RelayCommand]
    private async Task SyncEmailsAsync()
    {
        await ExecuteAsync(async () =>
        {
            try
            {
                // Generate 5 mock test emails
                var count = await _mockEmailService.GenerateMockEmailsAsync(5);
                
                // Reload dashboard data
                await RefreshDashboardDataAsync();
                
                // Show success message
                LastSyncStatus = $"? Generated {count} test cases at {DateTime.Now:g}";
            }
            catch (Exception ex)
            {
                SetError($"? Failed to generate test emails: {ex.Message}");
                throw;
            }
        }, "Generating test emails...");
    }

    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
    }

    [RelayCommand]
    private void OpenCase(Case? caseItem)
    {
        if (caseItem != null)
        {
            SelectedCase = caseItem;
            SelectedView = "CaseDetail";
        }
    }

    [RelayCommand]
    private void NavigateTo(string view)
    {
        SelectedView = view;
    }

    [RelayCommand]
    private void Logout()
    {
        _userService.Logout();
        // Navigate to login screen
    }

    public bool IsAdmin => _userService.IsAdmin();
    public bool IsManagerOrAdmin => _userService.IsManagerOrAdmin();
}
