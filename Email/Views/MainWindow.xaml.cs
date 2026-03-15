using EmailClientApp.Models;
using EmailClientApp.ViewModels;
using EmailClientApp.Views;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmailClientApp
{
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel; // ViewModel principal ligado a interface
        private EditEmailWindow editWindow = null; // Janela de edicao (mantida para evitar multiplas abertas)
        private TreeViewItem _lastSelectedTreeViewItem; // Guarda a ultima pasta selecionada no TreeView

        public MainWindow()
        {
            InitializeComponent();
            viewModel = new MainViewModel();
            DataContext = viewModel;

            // Liga eventos do controlo de pesquisa personalizado
            SearchBox.OnSearch += (category, query) =>
            {
                viewModel.ApplySearchFilter(category, query); // Aplica filtro de pesquisa baseado na categoria
            };

            SearchBox.OnReset += () =>
            {
                viewModel.ResetSearch(); // Remove filtro e mostra todos os emails da pasta atual
            };

            // Liga acoes do menu a metodos no ViewModel
            viewModel.EditRequested += OpenEditWindow;
            viewModel.EditStaticRequested += EditStaticInPlace;
        }

        // Evento disparado quando o utilizador faz duplo clique num email da lista
        private void EmailListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (viewModel.SelectedEmail != null)
            {
                // Mostra uma MessageBox com o assunto do email
                MessageBox.Show($"Subject: {viewModel.SelectedEmail.Subject}", "Email Subject");
            }
        }

        // Sai da aplicacao
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Abre janela modal para criar novo email (NewEmailWindow)
        private void NewMessage_Click(object sender, RoutedEventArgs e)
        {
            var newEmailWindow = new NewEmailWindow
            {
                Owner = this
            };

            // Define a pasta atual com base na selecao do TreeView
            if (MailboxTreeView.SelectedItem is TreeViewItem selectedItem &&
                selectedItem.Parent is TreeViewItem parent)
            {
                string folder = selectedItem.Header.ToString();
                string prefix = parent.Header.ToString().Contains("Work") ? "Work" : "Personal";
                newEmailWindow.DataContext = new EmailEditViewModel
                {
                    SelectedFolder = $"{prefix}:{folder}"
                };
            }

            // Quando o utilizador guarda o email (Send ou SaveDraft)
            bool? result = newEmailWindow.ShowDialog();

            if (result == true && newEmailWindow.CreatedEmail != null)
            {
                var email = newEmailWindow.CreatedEmail;
                viewModel.Emails.Add(email);

                // Adiciona ao filtro se o utilizador estiver na pasta correspondente
                if (viewModel.IsCurrentFolder(email.Folder))
                    viewModel.FilteredEmails.Add(email);
            }
        }

        // Atualiza lista de emails quando o utilizador muda de pasta no TreeView
        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is TreeViewItem item)
            {
                _lastSelectedTreeViewItem = item; // Guarda referencia
                string selectedFolder = item.Header.ToString();

                // Se for um item pai (Personal Mail ou Work Mail), mostra todos os emails dessa categoria
                if (item.HasItems)
                {
                    string mailboxPrefix = selectedFolder.Contains("Work") ? "Work" : "Personal";
                    var filtered = viewModel.Emails
                        .Where(email => email.Folder.StartsWith(mailboxPrefix + ":"))
                        .ToList();

                    viewModel.FilteredEmails.Clear();
                    foreach (var email in filtered)
                        viewModel.FilteredEmails.Add(email);
                }
                else
                {
                    // Se for um item filho (Inbox, Sent, Drafts...), filtra por pasta exata
                    string parent = (item.Parent as TreeViewItem)?.Header.ToString();
                    string mailboxPrefix = parent switch
                    {
                        "Personal Mail" => "Personal",
                        "Work Mail" => "Work",
                        _ => ""
                    };

                    string fullFolderName = string.IsNullOrEmpty(mailboxPrefix) ? selectedFolder : $"{mailboxPrefix}:{selectedFolder}";

                    viewModel.CurrentFolder = fullFolderName; // Guarda a pasta atual

                    var filtered = viewModel.Emails
                        .Where(email => email.Folder == fullFolderName)
                        .ToList();

                    viewModel.FilteredEmails.Clear();
                    foreach (var email in filtered)
                        viewModel.FilteredEmails.Add(email);
                }
            }
        }

        // Abre a janela de edicao (se ainda nao estiver aberta e houver um email selecionado)
        private void OpenEditWindow()
        {
            if (viewModel.SelectedEmail == null || editWindow != null)
                return;

            editWindow = new EditEmailWindow(viewModel); // Cria nova janela
            editWindow.BindEmail(viewModel.SelectedEmail); // Liga o email atual
            editWindow.Owner = this;
            editWindow.Closed += (s, e) => editWindow = null; // Quando for fechada, remove a referencia
            editWindow.Show(); // Mostra em modo nao modal
        }

        // Edicao inline para emails estaticos (apenas altera subject e content diretamente)
        private void EditStaticInPlace()
        {
            viewModel.SelectedEmail.Subject = "[Edited Static Subject]";
            viewModel.SelectedEmail.Content = "[Edited Static Content]";
        }

        // Entrada de menu que dispara abertura da janela de edicao
        private void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow();
        }
    }
}
