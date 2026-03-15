using EmailClientApp.Models;
using EmailClientApp.ViewModels;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace EmailClientApp.Views
{
    // Janela usada para editar ou visualizar um email existente
    public partial class EditEmailWindow : Window
    {
        private EmailEditViewModel viewModel; // ViewModel ligada aos campos da janela
        private EmailClientApp.Models.Email boundEmail; // Email original que esta a ser editado
        private readonly MainViewModel mainViewModel; // Referencia ao ViewModel principal

        // Construtor que recebe o MainViewModel da janela principal
        public EditEmailWindow(MainViewModel vm)
        {
            InitializeComponent();
            mainViewModel = vm;

            // Subscreve evento para saber quando o email selecionado muda
            mainViewModel.PropertyChanged += OnMainViewModelPropertyChanged;

            // Define a MainWindow como owner e mantem esta janela por cima
            this.Owner = Application.Current.MainWindow;
            this.Topmost = true;

            // Liga o email selecionado ao ViewModel de edicao
            BindEmail(vm.SelectedEmail);
        }

        // Atualiza os dados se o utilizador mudar de email enquanto esta janela estiver aberta
        private void OnMainViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(mainViewModel.SelectedEmail))
            {
                Dispatcher.Invoke(() =>
                {
                    var newEmail = mainViewModel.SelectedEmail;
                    if (newEmail != null)
                    {
                        BindEmail(newEmail);
                    }
                });
            }
        }

        // Liga um email especifico ao ViewModel e define se pode ser editado
        public void BindEmail(EmailClientApp.Models.Email email)
        {
            if (email == null) return;

            boundEmail = email;
            viewModel = EmailEditViewModel.FromEmail(email);

            // Apenas permite edicao se estiver na pasta Drafts
            viewModel.CanEdit = email.Folder != null && email.Folder.Contains("Drafts");

            DataContext = viewModel;
        }

        // Botao para adicionar ficheiros como anexos
        private void AddAttachment_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (var file in dialog.FileNames)
                {
                    if (!viewModel.Attachments.Contains(file))
                        viewModel.Attachments.Add(file);
                }
            }
        }

        // Botao para guardar alteracoes sem enviar (ficam em Drafts)
        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            // Atualiza propriedades do email original
            boundEmail.Subject = viewModel.Subject;
            boundEmail.Content = viewModel.Content;
            boundEmail.Sender = viewModel.Sender;
            boundEmail.Recipients = viewModel.RecipientsRaw.Split(',').Select(r => r.Trim()).ToList();
            boundEmail.Attachments = viewModel.Attachments.ToList();
            boundEmail.IsImportant = viewModel.IsImportant;

            boundEmail.NotifyAllPropertiesChanged(); // Atualiza UI

            this.Hide(); // Esconde a janela

            // Garante que a MainWindow volta a frente
            Application.Current.MainWindow.WindowState = WindowState.Normal;
            Application.Current.MainWindow.Activate();

            Dispatcher.InvokeAsync(() =>
            {
                this.Close(); // Fecha a janela em background
            }, System.Windows.Threading.DispatcherPriority.Background);
        }

        // Botao para enviar o email (muda a pasta para Sent)
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            // Atualiza dados do email
            boundEmail.Subject = viewModel.Subject;
            boundEmail.Content = viewModel.Content;
            boundEmail.Sender = viewModel.Sender;
            boundEmail.Recipients = viewModel.RecipientsRaw.Split(',').Select(r => r.Trim()).ToList();
            boundEmail.Attachments = viewModel.Attachments.ToList();
            boundEmail.IsImportant = viewModel.IsImportant;

            // Atualiza a pasta para Sent com base no prefixo
            string newFolder = boundEmail.Folder.Contains("Work") ? "Work:Sent" : "Personal:Sent";
            bool wasVisible = mainViewModel.IsCurrentFolder(boundEmail.Folder);
            boundEmail.Folder = newFolder;

            // Atualiza interface se necessario
            if (wasVisible || mainViewModel.IsCurrentFolder(newFolder))
            {
                mainViewModel.FilteredEmails.Clear();
                foreach (var mail in mainViewModel.Emails.Where(e => mainViewModel.IsCurrentFolder(e.Folder)))
                    mainViewModel.FilteredEmails.Add(mail);
            }

            // Reexecuta selecao da TreeView para forcar refresh visual
            Dispatcher.Invoke(() =>
            {
                if (mainViewModel != null && Application.Current.MainWindow is MainWindow mainWin)
                {
                    var method = mainWin.GetType().GetMethod("TreeView_SelectedItemChanged",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                    method?.Invoke(mainWin, new object[] {
                        mainWin.MailboxTreeView,
                        new RoutedPropertyChangedEventArgs<object>(null, mainWin.MailboxTreeView.SelectedItem)
                    });
                }
            });

            this.Hide(); // Esconde a janela

            Application.Current.MainWindow.WindowState = WindowState.Normal;
            Application.Current.MainWindow.Activate();

            Dispatcher.InvokeAsync(() =>
            {
                this.Close(); // Fecha definitivamente
            }, System.Windows.Threading.DispatcherPriority.Background);
        }

        // Validacao rigorosa dos campos do email antes de permitir guardar ou enviar
        private bool ValidateInput()
        {
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(viewModel.Sender))
            {
                MessageBox.Show("Sender field is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(viewModel.Sender, emailPattern))
            {
                MessageBox.Show("Sender must be a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(viewModel.RecipientsRaw))
            {
                MessageBox.Show("At least one recipient is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var recipients = viewModel.RecipientsRaw.Split(',')
                .Select(r => r.Trim())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .ToList();

            if (recipients.Count == 0)
            {
                MessageBox.Show("At least one recipient must be specified.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            foreach (var recipient in recipients)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(recipient, emailPattern))
                {
                    MessageBox.Show($"Invalid recipient email: {recipient}", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(viewModel.Subject) || viewModel.Subject.Length < 3)
            {
                MessageBox.Show("Subject must be at least 3 characters long.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(viewModel.Content) || viewModel.Content.Length < 5)
            {
                MessageBox.Show("Content must be at least 5 characters long.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
