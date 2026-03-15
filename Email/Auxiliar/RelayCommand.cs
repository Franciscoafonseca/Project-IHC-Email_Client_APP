using System;
using System.Windows.Input;

namespace EmailClientApp.Helpers
{
    // ✅ Esta classe implementa ICommand para permitir a ligação de comandos entre o ViewModel e a interface
    // gráfica (UI) no padrão MVVM (Model-View-ViewModel).
    // É essencial para os exercícios 3 e seguintes, onde comandos como "Add", "Delete" ou "Edit" são ligados à interface.

    public class RelayCommand : ICommand
    {
        // Armazena a ação a executar quando o comando for disparado
        private readonly Action execute;

        // Armazena a função que determina se o comando pode ser executado (por exemplo, desativar botão)
        private readonly Func<bool> canExecute;

        // Construtor da classe que recebe a ação a executar e, opcionalmente, uma função para validar a execução
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            // Se a ação for nula, lança uma exceção
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        // Este evento é necessário para que o WPF saiba quando deve reavaliar a possibilidade de executar um comando
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        // Define se o comando pode ser executado neste momento (por exemplo, se há um item selecionado)
        public bool CanExecute(object parameter) => canExecute == null || canExecute();

        // Executa a ação associada ao comando
        public void Execute(object parameter) => execute();
    }
}
