# Email Client

## Descrição

Este projeto consiste no desenvolvimento de um cliente de email em C# com WPF e XAML, seguindo o padrão MVVM. A aplicação permite visualizar emails, navegar por pastas, criar novas mensagens, editar drafts, pesquisar emails e gerir anexos.

## Funcionalidades principais

- visualização de emails por pasta;
- organização entre Personal Mail e Work Mail;
- criação de novos emails;
- guardar emails como draft;
- envio de emails;
- edição de drafts;
- eliminação de emails;
- marcação de emails importantes;
- pesquisa por assunto, remetente e destinatário;
- gestão de anexos;
- validação dos campos do email.

## Tecnologias utilizadas

- C#
- WPF
- XAML
- .NET
- MVVM

## Estrutura do projeto

- `Models/` - classes de dados, como o modelo de email;
- `ViewModels/` - lógica da aplicação e ligação entre dados e interface;
- `Views/` - janelas e controlos visuais;
- `Auxiliar/` - classes de apoio, como comandos;
- `Icons/` - ícones usados na interface.

## Componentes principais

- `Email` - modelo principal de um email;
- `MainViewModel` - gere listas de emails, filtros e comandos;
- `EmailEditViewModel` - suporta criação e edição;
- `RelayCommand` - implementação de comandos para MVVM;
- `MainWindow` - janela principal da aplicação;
- `NewEmailWindow` - criação de novos emails;
- `EditEmailWindow` - edição e envio de drafts;
- `SearchControl` - controlo reutilizável para pesquisa.

## Como executar

1. abrir a solução no Visual Studio;
2. compilar o projeto;
3. executar a aplicação.

## Conclusão

Este projeto demonstra a construção de uma aplicação desktop moderna para gestão de emails, aplicando conceitos de interface gráfica, data binding, comandos e arquitetura MVVM em WPF.
