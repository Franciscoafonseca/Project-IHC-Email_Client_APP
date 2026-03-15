using EmailClientApp.Models;
using EmailClientApp.ViewModels;
using Microsoft.Win32;
using System;
using System.Linq;
using System.Windows;

namespace EmailClientApp.Views
{
    public partial class NewEmailWindow : Window
    {
        // Propriedade publica para aceder ao email criado apos o Dialog ser fechado
        public EmailClientApp.Models.Email CreatedEmail { get; private set; }

        public NewEmailWindow()
        {
            InitializeComponent(); // Inicializa componentes visuais da janela
        }

        // Handler para o botao "Send"
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return; // So continua se validacao for bem-sucedida

            var email = BuildEmail(); // Cria objeto Email a partir dos inputs

            // Define a pasta como "Sent", dependendo se e Work ou Personal
            if (DataContext is EmailEditViewModel vm && vm.SelectedFolder != null)
            {
                string folderBase = vm.SelectedFolder.StartsWith("Work") ? "Work" : "Personal";
                email.Folder = $"{folderBase}:Sent";
            }
            else
            {
                email.Folder = "Personal:Sent";
            }

            CreatedEmail = email; // Atribui o email criado
            DialogResult = true;  // Fecha a janela modal com sucesso
        }

        // Handler para o botao "Save as Draft"
        private void SaveDraftButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            var email = BuildEmail();

            // Define a pasta como "Drafts"
            if (DataContext is EmailEditViewModel vm && vm.SelectedFolder != null)
            {
                string folderBase = vm.SelectedFolder.StartsWith("Work") ? "Work" : "Personal";
                email.Folder = $"{folderBase}:Drafts";
            }
            else
            {
                email.Folder = "Personal:Drafts";
            }

            CreatedEmail = email;
            DialogResult = true;
        }

        // Constroi o objeto Email a partir dos campos da interface
        private EmailClientApp.Models.Email BuildEmail()
        {
            return new EmailClientApp.Models.Email
            {
                Sender = SenderTextBox.Text.Trim(),
                Recipients = RecipientTextBox.Text.Split(',').Select(r => r.Trim()).ToList(),
                Subject = SubjectTextBox.Text.Trim(),
                Content = ContentTextBox.Text.Trim(),
                IsImportant = ImportantCheckBox.IsChecked == true,
                Attachments = AttachmentListBox.Items.Cast<string>().ToList(),
                Date = DateTime.Now
            };
        }

        // Fecha a janela sem criar email
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        // Handler para o icone "Add Attachment"
        private void AddAttachment_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "All Files|*.*"
            };

            // Adiciona todos os ficheiros selecionados ao ListBox de anexos
            if (dialog.ShowDialog() == true)
            {
                foreach (var file in dialog.FileNames)
                {
                    if (!AttachmentListBox.Items.Contains(file))
                        AttachmentListBox.Items.Add(file);
                }
            }
        }

        // Remove um anexo especifico clicado na interface
        private void RemoveAttachment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is string file &&
                AttachmentListBox.Items.Contains(file))
            {
                AttachmentListBox.Items.Remove(file);
            }
        }

        // Verifica se os campos obrigatorios estao corretamente preenchidos
        private bool ValidateInput()
        {
            // Expressao regular para verificar se o email tem formato valido
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            var sender = SenderTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(sender))
            {
                MessageBox.Show("Sender field is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(sender, emailPattern))
            {
                MessageBox.Show("Sender must be a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var recipientsRaw = RecipientTextBox.Text;
            if (string.IsNullOrWhiteSpace(recipientsRaw))
            {
                MessageBox.Show("At least one recipient is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var recipients = recipientsRaw.Split(',')
                                           .Select(r => r.Trim())
                                           .Where(r => !string.IsNullOrWhiteSpace(r))
                                           .ToList();

            if (recipients.Count == 0)
            {
                MessageBox.Show("At least one valid recipient is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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

            var subject = SubjectTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(subject) || subject.Length < 3)
            {
                MessageBox.Show("Subject must be at least 3 characters long.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var content = ContentTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(content) || content.Length < 5)
            {
                MessageBox.Show("Content must be at least 5 characters long.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
