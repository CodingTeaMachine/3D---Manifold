using System.Windows.Input;

namespace Frontend.Commands;

public class RelayCommand(Action<object?> execute, Func<bool>? canExecute = null) : ICommand
{
    public bool CanExecute(object? parameter)
        => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter)
        => execute(parameter);

    public event EventHandler? CanExecuteChanged;

    public void RaiseCanExecuteChanged()
        => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}