using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DialogModal.Models
{


    public class RelayCommand : ICommand
    {
        public RelayCommand(Action<object> execute)
         : this(execute, DefaultCanExecute)
        {
        }

        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            this.execute = execute ?? throw new ArgumentNullException("execute");
            this.canExecute = canExecute ?? throw new ArgumentNullException("canExecute");
        }

        public bool CanExecute(object parameter) => this?.canExecute(parameter) ?? false;
      
        public void Execute(object parameter) => execute(parameter);

        public void Execute(object sender, object val) => execute(new { Sender = sender, Val = val });

        public void OnCanExecuteChanged() => this?.CanExecuteChangedInternal?.Invoke(this, EventArgs.Empty);

        public event EventHandler CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
                this.CanExecuteChangedInternal += value;
            }

            remove
            {
                CommandManager.RequerySuggested -= value;
                this.CanExecuteChangedInternal -= value;
            }
        }

        public void Destroy()
        {
            this.canExecute = _ => false;
            this.execute = _ => { return; };
        }
        private static bool DefaultCanExecute(object parameter) => true;
      
        private Action<object> execute;

        private Predicate<object> canExecute;

        private event EventHandler CanExecuteChangedInternal;
    }
}

