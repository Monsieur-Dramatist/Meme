using System;
using System.Windows.Input;

namespace Presenter
{

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// Создаёт новую команду с делегатом выполнения и необязательным условием доступности.
        /// </summary>
        /// <param name="execute">Действие, выполняемое при вызове команды.</param>
        /// <param name="canExecute">Функция проверки возможности выполнения команды.</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        /// <summary>
        /// Определяет, доступна ли команда для выполнения в текущем состоянии.
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется).</param>
        /// <returns><see langword="true"/>, если команду можно выполнить; иначе <see langword="false"/>.</returns>
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>
        /// Выполняет привязанное к команде действие.
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется).</param>
        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}