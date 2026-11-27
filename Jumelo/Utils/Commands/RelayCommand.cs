using System.Windows.Input;

namespace Jumelo.Utils.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action _executer;
        private readonly Func<bool>? _peutExecuter;

        public RelayCommand(Action executer, Func<bool>? peutExecuter = null)
        {
            _executer = executer ?? throw new ArgumentNullException(nameof(executer));
            _peutExecuter = peutExecuter;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _peutExecuter?.Invoke() ?? true;

        public void Execute(object? parameter) => _executer();
    }
}
