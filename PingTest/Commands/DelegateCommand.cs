using System.Windows.Input;

namespace PingTest.Commands
{
    public class DelegateCommand : ICommand
    {
        private Action<object?>? action;

        public DelegateCommand(Action<object?>? action)
        {
            this.action = action;
        }

        public bool CanExecute(object? parameter)
        {
            if (action is null)
            {
                return false;
            }

            return true;
        }

        public void Execute(object? parameter)
        {
            action?.Invoke(parameter);
        }

        public event EventHandler? CanExecuteChanged;

        public void OnCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
