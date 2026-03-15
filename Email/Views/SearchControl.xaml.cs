using System;
using System.Windows;
using System.Windows.Controls;

namespace EmailClientApp.Views
{
    // UserControl reutilizavel para pesquisa de emails
    public partial class SearchControl : UserControl
    {
        // Evento emitido quando o utilizador clica em "Search"
        // Parametros: categoria selecionada (ex: Subject) e texto pesquisado
        public event Action<string, string> OnSearch;

        // Evento emitido quando o utilizador clica em "Reset"
        public event Action OnReset;

        public SearchControl()
        {
            InitializeComponent(); // Inicializa os componentes visuais do controlo
        }

        // Handler do clique no botao "Search"
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            // Verifica se ha uma categoria selecionada no ComboBox
            if (CategoryComboBox.SelectedItem is ComboBoxItem categoryItem)
            {
                var category = categoryItem.Content.ToString(); // Obtém a categoria (ex: "Subject")
                var query = SearchTextBox.Text.Trim();          // Limpa espacos do texto

                // So executa se a caixa de texto nao estiver vazia
                if (!string.IsNullOrWhiteSpace(query))
                    OnSearch?.Invoke(category, query); // Dispara o evento personalizado
            }
        }

        // Handler do clique no botao "Reset"
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear(); // Limpa o campo de pesquisa
            OnReset?.Invoke();     // Dispara o evento para reiniciar a lista de emails
        }
    }
}
