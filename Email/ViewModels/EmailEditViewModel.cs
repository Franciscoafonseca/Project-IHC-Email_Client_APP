using EmailClientApp.Models;
using EmailClientApp.Helpers;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace EmailClientApp.ViewModels
{
    // ✅ ViewModel usado para edição de emails (usado nas janelas de criação e edição)
    // Suporta data binding e validação, parte essencial do padrão MVVM
    public class EmailEditViewModel : INotifyPropertyChanged
    {
        // --- Campos editáveis ligados aos controles visuais via binding (TextBox, CheckBox, etc.) ---
        public string Sender { get; set; }
        public string RecipientsRaw { get; set; } // Campo em string que será transformado em lista depois
        public string Subject { get; set; }
        public string Content { get; set; }

        // --- Indica se o email é importante (ligado ao DataTrigger na UI) ---
        public bool IsImportant { get; set; }

        // --- Lista observável de anexos (visível e atualizável dinamicamente na interface) ---
        public ObservableCollection<string> Attachments { get; set; } = new();

        // --- Pasta onde será guardado o email (ex: Personal:Drafts ou Work:Sent) ---
        public string SelectedFolder { get; set; }

        // --- Comando para remover anexos (ligado ao botão de remoção) ---
        public ICommand RemoveAttachmentCommand { get; }

        // --- Indica se os campos podem ser editados (ex: desativado para emails que não são drafts) ---
        public bool CanEdit { get; set; } = true;

        // --- Construtor: inicializa o comando de remoção com o método apropriado ---
        public EmailEditViewModel()
        {
            RemoveAttachmentCommand = new RelayCommand<string>(RemoveAttachment);
        }

        // --- Remove um anexo da lista quando o utilizador clicar no botão de remover ---
        private void RemoveAttachment(string path)
        {
            if (Attachments.Contains(path))
                Attachments.Remove(path);
        }
        

        // ✅ Converte o ViewModel para um objeto Email (útil para guardar ou atualizar o modelo)
        public EmailClientApp.Models.Email ToEmail()
        {
            return new EmailClientApp.Models.Email
            {
                Sender = this.Sender,
                Recipients = this.RecipientsRaw.Split(',').Select(r => r.Trim()).ToList(),
                Subject = this.Subject,
                Content = this.Content,
                IsImportant = this.IsImportant,
                Attachments = this.Attachments.ToList()
            };
        }

        // ✅ Converte um objeto Email em ViewModel para popular os campos de edição
        public static EmailEditViewModel FromEmail(EmailClientApp.Models.Email email)
        {
            return new EmailEditViewModel
            {
                Sender = email.Sender,
                RecipientsRaw = string.Join(", ", email.Recipients),
                Subject = email.Subject,
                Content = email.Content,
                IsImportant = email.IsImportant,
                Attachments = new ObservableCollection<string>(email.Attachments)
            };
        }

        // --- Implementação de INotifyPropertyChanged (pode ser usada futuramente para campos editáveis dinâmicos) ---
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
