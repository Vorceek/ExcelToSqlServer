ExcelToSqlServer
================

Aplicação Console desenvolvida em .NET 10 para importação de dados de alunos a partir de um arquivo Excel (.xlsm) para um banco SQL Server, utilizando Entity Framework Core e ClosedXML.

* * * * *

Objetivo
--------

Ler um arquivo Excel contendo registros de alunos e persistir os dados na tabela `Alunos`, incluindo campos automáticos de auditoria:

-   `data_cadastro` → `DateTime.UtcNow`

-   `login_cadastro` → `"Vorceek"`

* * * * *

Tecnologias Utilizadas
----------------------

-   .NET 10 (Console Application)

-   C#

-   Entity Framework Core

-   SQL Server

-   ClosedXML

* * * * *

Estrutura do Projeto
--------------------

ExcelToSqlServer\
│\
├── Program.cs\
├── EntityContext.cs\
├── Aluno.cs\
├── AlunoImportService.cs\
└── dados_100_linhas.xlsm

* * * * *

Estrutura da Tabela no SQL Server
---------------------------------

A tabela deve ser criada com IDENTITY na chave primária:

CREATE TABLE Alunos (\
    id_aluno INT IDENTITY(1,1) PRIMARY KEY,\
    nome VARCHAR(100) NOT NULL,\
    data_nascimento DATE NOT NULL,\
    sexo CHAR(1) NOT NULL,\
    data_cadastro DATETIME NOT NULL,\
    login_cadastro VARCHAR(50) NOT NULL\
);

O campo `id_aluno` precisa ser `IDENTITY(1,1)` para permitir auto incremento.

* * * * *

Estrutura Esperada do Excel
---------------------------

O arquivo deve conter cabeçalho na primeira linha:

| Nome | DataNascimento | Sexo |
| --- | --- | --- |
| João | 2000-05-10 | M |
| Maria | 1999-02-20 | F |

### Mapeamento das Colunas

-   Coluna 1 → Nome

-   Coluna 2 → DataNascimento

-   Coluna 3 → Sexo (M ou F)

* * * * *

Configuração
------------

### 1\. Instalar Dependências

dotnet add package Microsoft.EntityFrameworkCore\
dotnet add package Microsoft.EntityFrameworkCore.SqlServer\
dotnet add package ClosedXML

* * * * *

### 2\. Configurar Connection String

No `Program.cs`:

var options = new DbContextOptionsBuilder<EntityContext>()\
    .UseSqlServer("Server=SEU_SERVIDOR;Database=SQL_DB_1;Trusted_Connection=True;TrustServerCertificate=True;")\
    .Options;

* * * * *

### 3\. Configurar Mapeamento da Entidade

No `EntityContext.cs`:

protected override void OnModelCreating(ModelBuilder modelBuilder)\
{\
    modelBuilder.Entity<Aluno>(entity =>\
    {\
        entity.ToTable("Alunos", "dbo");

        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)\
              .HasColumnName("id_aluno")\
              .ValueGeneratedOnAdd();

        entity.Property(e => e.Nome).HasColumnName("nome");\
        entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento");\
        entity.Property(e => e.Sexo).HasColumnName("sexo");\
        entity.Property(e => e.DataCadastro).HasColumnName("data_cadastro");\
        entity.Property(e => e.LoginCadastro).HasColumnName("login_cadastro");\
    });\
}

* * * * *

Executando o Projeto
--------------------

Certifique-se de que o arquivo Excel esteja configurado como:

-   Build Action → `Content`

-   Copy to Output Directory → `Copy if newer`

Depois execute:

dotnet run

### Saída esperada

100 alunos importados com sucesso.

* * * * *

Funcionamento do Fluxo
----------------------

1.  `Program.cs` inicializa o DbContext.

2.  `AlunoImportService`:

    -   Lê o arquivo Excel com ClosedXML.

    -   Percorre as linhas ignorando o cabeçalho.

    -   Cria objetos `Aluno`.

    -   Define automaticamente:

        -   `DataCadastro = DateTime.UtcNow`

        -   `LoginCadastro = "Vorceek"`

    -   Salva no banco com `SaveChangesAsync()`.

* * * * *

Observações
-----------

-   Executar o projeto duas vezes irá duplicar os registros.

-   O sistema não valida duplicidade.

-   Datas são gravadas em UTC.

-   Projeto baseado em abordagem Database-First.

* * * * *

Melhorias Futuras
-----------------

-   Validação para evitar duplicidade.

-   Log de erros por linha.

-   Importação em lote com controle de transação.

-   Receber caminho do arquivo via argumento.

-   Tratamento estruturado de exceções.

-   Evoluir para arquitetura em camadas.

* * * * *

Autor
-----

Desenvolvido por Vorceek.\
Projeto de estudo focado em integração Excel → EF Core → SQL Server.
