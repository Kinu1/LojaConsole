# LojaConsole

Projeto de estudo em C# com .NET, utilizando arquitetura em camadas, ADO.NET, SQL Server e Stored Procedures.

O sistema é um CRUD de produtos via console, permitindo cadastrar, listar, buscar, editar e remover produtos armazenados em um banco SQL Server.

## Tecnologias utilizadas

- C#
- .NET
- SQL Server
- ADO.NET
- Stored Procedures
- Git/GitHub

## Estrutura do projeto

```text
LojaConsole
│
├── Program.cs
│
└── Src
    ├── Models
    │   └── Produto.cs
    │
    ├── Repositories
    │   └── ProdutoRepository.cs
    │
    └── Services
        └── ProdutoService.cs
```

## Como funciona

O projeto foi organizado em camadas:

```text
Program.cs -> ProdutoService -> ProdutoRepository -> SQL Server
```

### Program.cs

Responsável pelo menu principal do sistema no console.

Opções disponíveis:

```text
1 - Listar produtos
2 - Cadastrar produto
3 - Buscar produto por Id
4 - Editar produto
5 - Remover produto
0 - Sair
```

### ProdutoService

Contém a lógica da aplicação.

Essa camada recebe os dados digitados pelo usuário, faz validações básicas e chama o repositório.

### ProdutoRepository

Responsável por acessar o banco de dados usando ADO.NET.

Essa camada utiliza:

- `SqlConnection`
- `SqlCommand`
- `SqlDataReader`
- `CommandType.StoredProcedure`

### Produto

Classe que representa a tabela `Produtos` do banco de dados.

```csharp
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}
```

## Banco de dados

O projeto utiliza o banco:

```text
LojaDb
```

String de conexão usada no projeto:

```csharp
_connectionString = @"Server=localhost\sqlexpress;Database=LojaDb;Trusted_Connection=True;TrustServerCertificate=True;";
```

Caso seu SQL Server tenha outro nome de instância, altere o trecho para:

```text
localhost\sqlexpress
```

para o nome correto do seu servidor.

## Script SQL

Execute os comandos abaixo no SQL Server Management Studio.

### Criar tabela

```sql
CREATE TABLE Produtos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Preco DECIMAL(10,2) NOT NULL,
    Estoque INT NOT NULL
);
```

### Procedure para listar produtos

```sql
CREATE PROCEDURE Produto_Listar
AS
BEGIN
    SELECT
        Id,
        Nome,
        Preco,
        Estoque
    FROM Produtos;
END;
```

### Procedure para buscar produto por Id

```sql
CREATE PROCEDURE Produto_BuscarPorId
(
    @Id INT
)
AS
BEGIN
    SELECT
        Id,
        Nome,
        Preco,
        Estoque
    FROM Produtos
    WHERE Id = @Id;
END;
```

### Procedure para inserir produto

```sql
CREATE PROCEDURE Produto_Inserir
(
    @Nome VARCHAR(100),
    @Preco DECIMAL(10,2),
    @Estoque INT
)
AS
BEGIN
    INSERT INTO Produtos
    (
        Nome,
        Preco,
        Estoque
    )
    VALUES
    (
        @Nome,
        @Preco,
        @Estoque
    );
END;
```

### Procedure para editar produto

```sql
CREATE PROCEDURE Produto_Editar
(
    @Id INT,
    @Nome VARCHAR(100),
    @Preco DECIMAL(10,2),
    @Estoque INT
)
AS
BEGIN
    UPDATE Produtos
    SET
        Nome = @Nome,
        Preco = @Preco,
        Estoque = @Estoque
    WHERE Id = @Id;
END;
```

### Procedure para remover produto

```sql
CREATE PROCEDURE Produto_Remover
(
    @Id INT
)
AS
BEGIN
    DELETE FROM Produtos
    WHERE Id = @Id;
END;
```

## Como executar o projeto

Clone o repositório:

```bash
git clone git clone https://github.com/Kinu1/LojaCRUD
```

Entre na pasta do projeto:

```bash
cd LojaConsole
```

Restaure os pacotes:

```bash
dotnet restore
```

Execute o projeto:

```bash
dotnet run
```

## Pacote necessário

O projeto usa o pacote `Microsoft.Data.SqlClient`.

Caso precise instalar manualmente:

```bash
dotnet add package Microsoft.Data.SqlClient
```

## Funcionalidades

- Cadastrar produto
- Listar produtos
- Buscar produto por Id
- Editar produto
- Remover produto
- Validação básica de entradas numéricas no console

## Observações

Este projeto foi desenvolvido para fins de estudo, com foco em:

- Praticar C#
- Entender arquitetura em camadas
- Usar ADO.NET
- Executar Stored Procedures no SQL Server
- Organizar melhor responsabilidades entre Model, Service e Repository
