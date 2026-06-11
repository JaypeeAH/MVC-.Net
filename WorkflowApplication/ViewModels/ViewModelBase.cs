using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WorkflowApplication.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string busyMessage = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    protected void ClearError()
    {
        ErrorMessage = string.Empty;
    }

    protected void SetError(string message)
    {
        ErrorMessage = message;
    }

    protected async Task ExecuteAsync(Func<Task> operation, string busyMessage = "Processing...")
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            BusyMessage = busyMessage;
            ClearError();

            await operation();
        }
        catch (Exception ex)
        {
            SetError(ex.Message);
        }
        finally
        {
            IsBusy = false;
            BusyMessage = string.Empty;
        }
    }
}
