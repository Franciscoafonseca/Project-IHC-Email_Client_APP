using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using EmailClientApp.Models;
using EmailClientApp.Helpers;
using EmailClientApp.Views;

namespace EmailClientApp.ViewModels
{
    // ✅ ViewModel principal da aplicação (MVVM)
    // Gere o estado global dos emails, pastas e comandos do menu
    public class MainViewModel : INotifyPropertyChanged
    {
        // Lista completa de todos os emails carregados
        public ObservableCollection<EmailClientApp.Models.Email> Emails { get; set; } = new();

        // Lista visível após filtragem ou seleção de pasta
        public ObservableCollection<EmailClientApp.Models.Email> FilteredEmails { get; set; } = new();

        // Email atualmente selecionado (ListView + detalhes)
        private EmailClientApp.Models.Email selectedEmail;
        public EmailClientApp.Models.Email SelectedEmail
        {
            get => selectedEmail;
            set
            {
                selectedEmail = value;
                OnPropertyChanged(nameof(SelectedEmail));
                CommandManager.InvalidateRequerySuggested(); // Atualiza estado de comandos (ex: habilitar botão Edit)
            }
        }

        // Pasta de emails atualmente selecionada (ex: "Work:Inbox")
        public string CurrentFolder { get; set; }

        // Comandos usados nos itens do menu
        public ICommand AddStaticCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand EditStaticCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleImportanceCommand { get; }

        // Ações delegadas que a View executa (ex: abrir janelas de edição)
        public Action? EditRequested { get; set; }
        public Action? EditStaticRequested { get; set; }

        // Construtor
        public MainViewModel()
        {
            // ✅ Adiciona um email estático (fixo) como draft — Ex.3
            AddStaticCommand = new RelayCommand(AddStaticEmail, () => SelectedEmail != null && IsInDraftsFolder(SelectedEmail));

            // ✅ Comando para abrir a janela de edição de email (não estático) — Ex.4
            EditCommand = new RelayCommand(
                () => EditRequested?.Invoke(),
                () => SelectedEmail != null && !SelectedEmail.IsStatic && IsInDraftsFolder(SelectedEmail)
            );

            // ✅ Edita diretamente emails estáticos no código — Ex.3
            EditStaticCommand = new RelayCommand(
                EditStaticInPlace,
                () => SelectedEmail != null && SelectedEmail.IsStatic && IsInDraftsFolder(SelectedEmail)
            );

            // ✅ Elimina email selecionado — Ex.3
            DeleteCommand = new RelayCommand(DeleteSelectedEmail, () => SelectedEmail != null);

            // ✅ Alterna estado de importância — Ex.2 (ligado a DataTrigger na UI)
            ToggleImportanceCommand = new RelayCommand(() =>
            {
                if (SelectedEmail != null)
                    SelectedEmail.IsImportant = !SelectedEmail.IsImportant;
            });

            // ✅ Carrega emails simulados ao iniciar — Ex.2
            LoadSampleEmails();
        }

        // ✅ Verifica se o email pertence a uma pasta Drafts
        private bool IsInDraftsFolder(EmailClientApp.Models.Email email)
        {
            return email?.Folder != null && email.Folder.Contains("Drafts");
        }

        // ✅ Edição direta de emails estáticos (sem abrir nova janela)
        private void EditStaticInPlace()
        {
            if (SelectedEmail == null) return;
            SelectedEmail.Subject = "[Edited Static Subject]";
            SelectedEmail.Content = "[Edited Static Content]";
            OnPropertyChanged(nameof(SelectedEmail)); // Atualiza bindings
        }

        // ✅ Cria e adiciona novo email fixo (hardcoded) na pasta Drafts
        private void AddStaticEmail()
        {
            var email = new EmailClientApp.Models.Email
            {
                Sender = "static@info.com",
                Recipients = new() { "receiver@example.com" },
                Subject = "Static Email",
                Content = "This is a hard-coded email.",
                Folder = "Personal:Drafts",
                Date = DateTime.Now,
                Attachments = new(),
                IsStatic = true,
                IsImportant = false
            };
            Emails.Add(email);
            FilteredEmails.Add(email); // ✅ Já visível se estiver na pasta selecionada
        }

        // ✅ Remove o email selecionado das listas
        private void DeleteSelectedEmail()
        {
            if (SelectedEmail != null)
            {
                Emails.Remove(SelectedEmail);
                FilteredEmails.Remove(SelectedEmail);
                SelectedEmail = null;
            }
        }

        // ✅ Aplica filtro de pesquisa (Ex.5 — UserControl)
        public void ApplySearchFilter(string category, string query)
        {
            if (string.IsNullOrWhiteSpace(query) || string.IsNullOrWhiteSpace(category))
            {
                ResetSearch();
                return;
            }

            var lower = query.ToLower();

            // Pesquisa por categoria (Subject, Sender, Recipient)
            var filtered = Emails.Where(email =>
                email.Folder == CurrentFolder &&
                (category switch
                {
                    "Subject" => email.Subject.ToLower().Contains(lower),
                    "Sender" => email.Sender.ToLower().Contains(lower),
                    "Recipient" => email.RecipientList.ToLower().Contains(lower),
                    _ => false
                }));

            FilteredEmails.Clear();
            foreach (var email in filtered)
                FilteredEmails.Add(email);
        }

        // ✅ Restaura todos os emails da pasta atual
        public void ResetSearch()
        {
            FilteredEmails.Clear();
            foreach (var email in Emails.Where(e => e.Folder == CurrentFolder))
                FilteredEmails.Add(email);
        }

        // ✅ Carrega emails de exemplo para cada pasta e categoria — Ex.2.3
        private void LoadSampleEmails()
        {
            void Add(string sender, string[] recipients, string subject, string content, bool important, string folder, string[] attachments)
            {
                Emails.Add(new EmailClientApp.Models.Email
                {
                    Sender = sender,
                    Recipients = new(recipients),
                    Subject = subject,
                    Content = content,
                    IsImportant = important,
                    Folder = folder,
                    Attachments = new(attachments),
                    Date = DateTime.Now,
                    IsRead = false
                });
            }
            // 🔁 Adiciona exemplos para todas as categorias/pastas (Personal e Work)
            // (Inbox, Sent, Drafts, Trash, Archive, Meetings...)
            // Personal Mail
            Add("john@example.com", new[] { "you@example.com" }, "Welcome", "Welcome to Personal inbox", false, "Personal:Inbox", new string[] { });
            Add("support@personal.com", new[] { "you@example.com" }, "Alert", "Something happened", true, "Personal:Inbox", new[] { "alert.txt" });
            Add("news@site.com", new[] { "you@example.com" }, "Newsletter", "Your monthly update", false, "Personal:Inbox", new string[] { });

            Add("me@example.com", new[] { "friend@example.com" }, "Trip Photos", "Sent you some pics", false, "Personal:Sent", new[] { "photo1.jpg" });
            Add("me@example.com", new[] { "family@example.com" }, "Family Event", "Details inside", false, "Personal:Sent", new string[] { });
            Add("me@example.com", new[] { "boss@example.com" }, "Invoice", "Attached invoice", true, "Personal:Sent", new[] { "invoice.pdf" });

            Add("me@example.com", new[] { "draft@draft.com" }, "Unfinished", "Still thinking...", false, "Personal:Drafts", new string[] { });
            Add("me@example.com", new[] { "draft2@draft.com" }, "Second Draft", "Idea ongoing", true, "Personal:Drafts", new string[] { });
            Add("me@example.com", new[] { "draft3@draft.com" }, "Notes", "Some notes...", false, "Personal:Drafts", new string[] { });

            Add("trash@example.com", new[] { "you@example.com" }, "Deleted", "This was deleted", false, "Personal:Trash", new string[] { });
            Add("ads@example.com", new[] { "you@example.com" }, "Ad", "Buy now!", false, "Personal:Trash", new string[] { });
            Add("spam@fake.com", new[] { "you@example.com" }, "WINNER!!!", "You won a million", true, "Personal:Trash", new string[] { });

            Add("archive@example.com", new[] { "you@example.com" }, "Archived 2021", "Old message", false, "Personal:Archive", new string[] { });
            Add("archive@example.com", new[] { "you@example.com" }, "Archived 2022", "Another old", false, "Personal:Archive", new string[] { });
            Add("archive@example.com", new[] { "you@example.com" }, "Tax Docs", "2022 taxes", true, "Personal:Archive", new[] { "tax2022.pdf" });

            // Work Mail
            Add("manager@work.com", new[] { "you@work.com" }, "Meeting Update", "Agenda attached", true, "Work:Inbox", new[] { "agenda.pdf" });
            Add("hr@work.com", new[] { "you@work.com" }, "Policy", "New HR policy", false, "Work:Inbox", new string[] { });
            Add("it@work.com", new[] { "you@work.com" }, "Outage", "Systems offline", true, "Work:Inbox", new string[] { });

            Add("you@work.com", new[] { "colleague@work.com" }, "Request", "Please approve", false, "Work:Sent", new string[] { });
            Add("you@work.com", new[] { "lead@work.com" }, "Report", "Q1 report ready", true, "Work:Sent", new[] { "q1.pdf" });
            Add("you@work.com", new[] { "dev@work.com" }, "Bug Report", "Details attached", false, "Work:Sent", new[] { "bug.txt" });

            Add("you@work.com", new[] { "draft@work.com" }, "Pending task", "Still drafting", false, "Work:Drafts", new string[] { });
            Add("you@work.com", new[] { "draft2@work.com" }, "Ideas", "Work ideas", false, "Work:Drafts", new string[] { });
            Add("you@work.com", new[] { "draft3@work.com" }, "Proposal", "Working on proposal", true, "Work:Drafts", new string[] { });

            Add("trash@work.com", new[] { "you@work.com" }, "Outdated", "Delete me", false, "Work:Trash", new string[] { });
            Add("trash@work.com", new[] { "you@work.com" }, "Duplicate", "Unnecessary", false, "Work:Trash", new string[] { });
            Add("spam@phishing.com", new[] { "you@work.com" }, "URGENT!", "Update your account", true, "Work:Trash", new string[] { });

            Add("meeting@work.com", new[] { "team@work.com" }, "Minutes", "Last meeting notes", false, "Work:Meetings", new[] { "minutes.pdf" });
            Add("meeting@work.com", new[] { "team@work.com" }, "Planning", "Plan ahead", false, "Work:Meetings", new string[] { });
            Add("ceo@work.com", new[] { "you@work.com" }, "Strategy", "Next year goals", true, "Work:Meetings", new string[] { });
            // ✅ Copia todos os emails para a lista visível

            foreach (var email in Emails)
                FilteredEmails.Add(email);
        }
        // ✅ Verifica se a pasta atualmente filtrada corresponde à fornecida
        public bool IsCurrentFolder(string folder)
        {
            return FilteredEmails.Any() && FilteredEmails.First().Folder == folder;
        }

        // --- Suporte ao mecanismo de binding (notifica a interface de alterações nas propriedades) ---
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
