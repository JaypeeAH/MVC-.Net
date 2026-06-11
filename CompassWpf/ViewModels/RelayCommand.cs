using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CompassWpf.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object? parameter) => _execute(parameter);
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute((T?)parameter);

        public void Execute(object? parameter) => _execute((T?)parameter);
    }

    /// <summary>
    /// Async command that prevents re-entrant execution and routes exceptions
    /// to the WPF dispatcher unhandled-exception handler instead of swallowing them.
    /// </summary>
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private int _isExecuting;   // 0 = idle, 1 = running  (Interlocked)

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) =>
            Interlocked.CompareExchange(ref _isExecuting, 0, 0) == 0
            && (_canExecute == null || _canExecute());

        public void Execute(object? parameter)
        {
            if (Interlocked.CompareExchange(ref _isExecuting, 1, 0) != 0)
                return;   // already running – drop re-entrant click

            CommandManager.InvalidateRequerySuggested();

            _ = ExecuteAsync();
        }

        private async Task ExecuteAsync()
        {
            try
            {
                await _execute();
            }
            catch (Exception ex)
            {
                // Route to the global dispatcher handler so it is visible in logs
                System.Windows.Application.Current.Dispatcher.Invoke(() => throw ex);
            }
            finally
            {
                Interlocked.Exchange(ref _isExecuting, 0);
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    /// <summary>Generic async command — same re-entrancy protection as AsyncRelayCommand.</summary>
    public class AsyncRelayCommand<T> : ICommand
    {
        private readonly Func<T?, Task> _execute;
        private readonly Func<T?, bool>? _canExecute;
        private int _isExecuting;

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public AsyncRelayCommand(Func<T?, Task> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) =>
            Interlocked.CompareExchange(ref _isExecuting, 0, 0) == 0
            && (_canExecute == null || _canExecute((T?)parameter));

        public void Execute(object? parameter)
        {
            if (Interlocked.CompareExchange(ref _isExecuting, 1, 0) != 0)
                return;

            CommandManager.InvalidateRequerySuggested();

            _ = ExecuteAsync((T?)parameter);
        }

        private async Task ExecuteAsync(T? parameter)
        {
            try
            {
                await _execute(parameter);
            }
            catch (Exception ex)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() => throw ex);
            }
            finally
            {
                Interlocked.Exchange(ref _isExecuting, 0);
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }
}

