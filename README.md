# 📚 EmprestimoMvc - Sistema de Gerenciamento de Empréstimos

Sistema web desenvolvido em ASP.NET Core MVC para gerenciamento de empréstimos de livros, com autenticação de usuários e controle de sessão.

## 📋 Índice

- [Sobre o Projeto](#sobre-o-projeto)
- [Tecnologias](#tecnologias)
- [Funcionalidades](#funcionalidades)
- [Pré-requisitos](#pré-requisitos)
- [Instalação](#instalação)
- [Configuração](#configuração)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Uso](#uso)
- [Migrations](#migrations)
- [Contribuindo](#contribuindo)

## 🎯 Sobre o Projeto

O **EmprestimoMvc** é uma aplicação web que permite gerenciar empréstimos de livros de forma simples e eficiente. O sistema conta com autenticação de usuários, controle de sessão e CRUD completo para empréstimos.

### Principais Características

- ✅ Sistema de autenticação e registro de usuários
- ✅ Gerenciamento completo de empréstimos (CRUD)
- ✅ Controle de sessão
- ✅ Criptografia de senhas (Hash + Salt)
- ✅ Interface responsiva com Bootstrap
- ✅ Exportação de dados para Excel (ClosedXML)

## 🚀 Tecnologias

Este projeto foi desenvolvido com as seguintes tecnologias:

- **[.NET 8.0](https://dotnet.microsoft.com/)** - Framework principal
- **[ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/)** - Padrão MVC
- **[Entity Framework Core 8.0](https://docs.microsoft.com/ef/core/)** - ORM para acesso a dados
- **[SQL Server](https://www.microsoft.com/sql-server)** - Banco de dados
- **[Bootstrap](https://getbootstrap.com/)** - Framework CSS
- **[jQuery](https://jquery.com/)** - Biblioteca JavaScript
- **[ClosedXML](https://github.com/ClosedXML/ClosedXML)** - Geração de arquivos Excel
- **[Newtonsoft.Json](https://www.newtonsoft.com/json)** - Manipulação de JSON

## ✨ Funcionalidades

### 🔐 Autenticação

- Registro de novos usuários
- Login com email e senha
- Logout
- Senha criptografada com Hash e Salt

### 📖 Gerenciamento de Empréstimos

- Listar todos os empréstimos
- Cadastrar novo empréstimo
- Editar empréstimo existente
- Deletar empréstimo
- Exportar dados para Excel

### 👤 Controle de Sessão

- Sessão de usuário logado
- Proteção de rotas
- Redirecionamento automático para login

## 📦 Pré-requisitos

Antes de começar, você precisa ter instalado em sua máquina:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB, Express ou versão completa)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

## 🔧 Instalação

1. Clone o repositório:

```bash
git clone <url-do-repositorio>
cd EmprestimoMvc
```

2. Restaure os pacotes NuGet:

```bash
dotnet restore
```

3. Configure a string de conexão no arquivo `appsettings.json` (veja seção [Configuração](#configuração))

4. Execute as migrations para criar o banco de dados:

```bash
dotnet ef database update
```

5. Execute o projeto:

```bash
dotnet run
```

6. Acesse a aplicação em: `https://localhost:7xxx` (a porta será exibida no terminal)

## ⚙️ Configuração

### String de Conexão

Edite o arquivo `appsettings.json` e configure sua string de conexão:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmprestimoDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Exemplos de Connection String:**

- **LocalDB:**

  ```
  Server=(localdb)\\mssqllocaldb;Database=EmprestimoDB;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server Express:**

  ```
  Server=localhost\\SQLEXPRESS;Database=EmprestimoDB;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server com autenticação:**
  ```
  Server=localhost;Database=EmprestimoDB;User Id=seu_usuario;Password=sua_senha;TrustServerCertificate=True;
  ```

## 📁 Estrutura do Projeto

```
EmprestimoMvc/
├── Controllers/          # Controladores MVC
│   ├── EmprestimoController.cs
│   ├── HomeController.cs
│   └── LoginController.cs
├── Data/                 # Contexto do banco de dados
│   └── DbEmprestimoContext.cs
├── DTO/                  # Data Transfer Objects
│   ├── EmprestimoDTO.cs
│   ├── UsuarioLoginDTO.cs
│   └── UsuarioRegisterDTO.cs
├── Migrations/           # Migrations do Entity Framework
├── Models/               # Modelos de domínio
│   ├── EmprestimoModel.cs
│   ├── ResponseModel.cs
│   └── UsuarioModel.cs
├── Service/              # Camada de serviços
│   ├── EmprestimoService/
│   ├── LoginService/
│   ├── SenhaService/
│   └── SessaoService/
├── Views/                # Views Razor
│   ├── Emprestimo/
│   ├── Home/
│   ├── Login/
│   └── Shared/
└── wwwroot/              # Arquivos estáticos (CSS, JS, imagens)
```

### 🏗️ Arquitetura

O projeto segue a arquitetura MVC (Model-View-Controller) com separação de responsabilidades:

- **Controllers**: Recebem requisições HTTP e coordenam as ações
- **Models**: Representam as entidades do domínio
- **Views**: Interface do usuário (Razor Pages)
- **Services**: Lógica de negócio e regras da aplicação
- **DTOs**: Objetos para transferência de dados entre camadas
- **Data**: Acesso a dados e configuração do EF Core

## 📖 Uso

### Primeiro Acesso

1. Ao iniciar a aplicação, você será direcionado para a tela de login
2. Clique em "Registrar" para criar uma nova conta
3. Preencha os dados:
   - Nome
   - Email
   - Senha
4. Após o registro, faça login com suas credenciais

### Gerenciando Empréstimos

1. Na página inicial, clique em "Empréstimos"
2. Para cadastrar um novo empréstimo:
   - Clique em "Novo Empréstimo"
   - Preencha os campos:
     - Recebedor (quem está recebendo o livro)
     - Fornecedor (quem está emprestando)
     - Livro Emprestado
     - Data do Empréstimo
   - Clique em "Salvar"
3. Para editar ou excluir, use os botões de ação na tabela

### Exportar Dados

- Na listagem de empréstimos, clique no botão "Exportar para Excel"
- O arquivo será baixado automaticamente

## 🗄️ Migrations

O projeto utiliza Entity Framework Core Migrations para gerenciar o esquema do banco de dados.

### Migrations Existentes

1. **CreateDb** (20260120214314): Cria a tabela de empréstimos
2. **AdicionandoTabelaUsuario** (20260124184543): Adiciona a tabela de usuários

### Comandos Úteis

```bash
# Aplicar todas as migrations
dotnet ef database update

# Criar nova migration
dotnet ef migrations add NomeDaMigration

# Reverter última migration
dotnet ef database update NomeMigrationAnterior

# Remover última migration (sem aplicar)
dotnet ef migrations remove

# Gerar script SQL
dotnet ef migrations script
```

## 🔒 Segurança

- **Senhas**: Armazenadas usando Hash (SHA512) + Salt único por usuário
- **Sessão**: Controle de sessão com cookies HttpOnly
- **HTTPS**: Redirecionamento automático para HTTPS em produção
- **Validação**: Validação de dados no client-side e server-side

## 🛠️ Scripts Úteis

```bash
# Compilar o projeto
dotnet build

# Executar em modo de desenvolvimento
dotnet run

# Executar em modo watch (reload automático)
dotnet watch run

# Executar testes (se houver)
dotnet test

# Publicar para produção
dotnet publish -c Release
```

## 📝 Modelos de Dados

### EmprestimoModel

```csharp
- Id: int
- Recebedor: string
- Fornecedor: string
- LivroEmprestado: string
- DataEmprestimo: DateTime
```

### UsuarioModel

```csharp
- Id: int
- Nome: string
- Email: string
- SenhaHash: byte[]
- SenhaSalt: byte[]
```

## 🤝 Contribuindo

Contribuições são sempre bem-vindas!

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
3. Commit suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
4. Push para a branch (`git push origin feature/MinhaFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto é um projeto de estudos.

---

⌨️ Desenvolvido com ❤️ para aprendizado de ASP.NET Core MVC
