using System;
using System.Windows.Input;

namespace EmailClientApp.Helpers
{
    // ✅ Implementação genérica de RelayCommand que permite passar um parâmetro ao comando.
    // Esta versão é útil para comandos que precisam de um argumento (por exemplo, um caminho de ficheiro a remover).
    // É essencial, por exemplo, para o botão de remover attachments, onde passas o path como argumento.

    public class RelayCommand<T> : ICommand
    {
        // Armazena a ação a executar, com um parâmetro do tipo T
        private readonly Action<T> _execute;

        // Função que determina se o comando pode ser executado (recebe T como argumento)
        private readonly Predicate<T> _canExecute;

        // Construtor do comando com parâmetro
        public RelayCommand(Action<T> execute, Predicate<T> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Define se o comando pode ser executado com o parâmetro fornecido
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute((T)parameter);
        }

        // Executa a ação com o parâmetro
        public void Execute(object parameter)
        {
            _execute((T)parameter);
        }

        // Notifica o WPF quando deve reavaliar a execução do comando
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
