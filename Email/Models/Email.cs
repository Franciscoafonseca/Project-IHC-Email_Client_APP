using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace EmailClientApp.Models
{
    // ✅ Classe que representa a estrutura de um e-mail completo.
    // Esta classe implementa INotifyPropertyChanged para permitir data binding e reatividade no MVVM.

    public class Email : INotifyPropertyChanged
    {
        // ✅ Identifica se o email foi criado como "static" via comando especial
        public bool IsStatic { get; set; }

        // --- Propriedade: Remetente do email ---
        private string sender;
        public string Sender
        {
            get => sender;
            set
            {
                sender = value;
                OnPropertyChanged(nameof(Sender));
            }
        }

        // --- Propriedade: Lista de destinatários ---
        private List<string> recipients;
        public List<string> Recipients
        {
            get => recipients;
            set
            {
                recipients = value;
                OnPropertyChanged(nameof(Recipients));
                OnPropertyChanged(nameof(RecipientList)); // Atualiza também a string formatada visível na UI
            }
        }

        // --- Propriedade: Assunto do email ---
        private string subject;
        public string Subject
        {
            get => subject;
            set
            {
                subject = value;
                OnPropertyChanged(nameof(Subject));
            }
        }

        // --- Propriedade: Conteúdo do email ---
        private string content;
        public string Content
        {
            get => content;
            set
            {
                content = value;
                OnPropertyChanged(nameof(Content));
            }
        }

        // --- Propriedade: Marca email como importante (usado com DataTrigger para destacar visualmente) ---
        private bool isImportant;
        public bool IsImportant
        {
            get => isImportant;
            set
            {
                if (isImportant != value)
                {
                    isImportant = value;
                    OnPropertyChanged(nameof(IsImportant));
                }
            }
        }

        // --- Propriedade: Lista de caminhos dos anexos ---
        private List<string> attachments;
        public List<string> Attachments
        {
            get => attachments;
            set
            {
                attachments = value;
                OnPropertyChanged(nameof(Attachments));
            }
        }

        // --- Propriedade: Data e hora em que o email foi criado ---
        public DateTime Date { get; set; }

        // --- Propriedade: Pasta onde o email se encontra (ex: Inbox, Drafts, Sent) ---
        private string folder;
        public string Folder
        {
            get => folder;
            set
            {
                folder = value;
                OnPropertyChanged(nameof(Folder));
            }
        }

        // --- Propriedade: Define se o email foi lido ---
        public bool IsRead { get; set; }

        // --- Propriedade extra opcional: prioridade textual do email (não obrigatória no enunciado) ---
        private string priority;
        public string Priority
        {
            get => priority;
            set
            {
                priority = value;
                OnPropertyChanged(nameof(Priority));
            }
        }

        // ✅ Notifica a alteração de todas as propriedades manualmente — útil após edição de email
        public void NotifyAllPropertiesChanged()
        {
            OnPropertyChanged(nameof(Sender));
            OnPropertyChanged(nameof(Recipients));
            OnPropertyChanged(nameof(Subject));
            OnPropertyChanged(nameof(Content));
            OnPropertyChanged(nameof(IsImportant));
            OnPropertyChanged(nameof(Attachments));
            OnPropertyChanged(nameof(Date));
            OnPropertyChanged(nameof(Folder));
            OnPropertyChanged(nameof(Priority));
            OnPropertyChanged(nameof(RecipientList));
        }

        // ✅ Retorna os destinatários formatados como uma string para exibição
        public string RecipientList => string.Join(", ", Recipients ?? new());

        // --- Implementação do INotifyPropertyChanged para reatividade e ligação à UI ---
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
