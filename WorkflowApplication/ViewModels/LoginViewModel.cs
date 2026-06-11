using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WorkflowApplication.Services;

namespace WorkflowApplication.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly UserService _userService;
    private readonly Action<bool> _onLoginComplete;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool rememberMe = false;

    public LoginViewModel(UserService userService, Action<bool> onLoginComplete)
    {
        _userService = userService;
        _onLoginComplete = onLoginComplete;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        await ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                SetError("Please enter a username");
                return;
            }

            var success = await _userService.LoginAsync(Username, Password);
            
            if (success)
            {
                _onLoginComplete(true);
            }
            else
            {
                SetError("Invalid username or password. Please try again.");
            }
        }, "Logging in...");
    }

    [RelayCommand]
    private void Cancel()
    {
        _onLoginComplete(false);
    }
}
