| Nome | RM |
 Henrique Pontes Oliveira | RM98036 |
 Levy Nascimento Junior   | RM98655 |
 Rafael Autieri dos Anjos | RM550885|
 Rafael Carvalho Mattos   | RM99874 |
 Vinicius Santos Yamashita de Farias | rm550885 |



# XP Investimentos – API Web em C#

Este repositório apresenta uma implementação completa de uma API RESTful em C# utilizando ASP.NET Core 8 e Entity Framework Core com SQLite para persistência de dados. A temática é baseada na XP Investimentos, permitindo o gerenciamento de clientes e de suas carteiras de investimento (com descrição dos objetivos). Esta solução cumpre os critérios propostos para avaliação, incluindo estruturação de classes, manipulação de arquivos, CRUD completo, interface web, documentação e diagramas de arquitetura.



## Visão Geral

- **API Web**: endpoints REST com autenticação JWT.  
- **Entidades**: Client e Portfolio em relação 1:N.  
- **Persistência**: SQLite com EF Core.  
- **Arquivos**: exporta clientes + carteiras em **JSON/TXT**; importa JSON.  
- **Interface**: Swagger para testes e Console UI que consome a API.



## Como Rodar

> Requisitos: .NET SDK 8 instalado.


# criar diretório do banco
mkdir -p src/XpInvestimentos.Api/data

# rodar a API na porta 5000
dotnet run --project src/XpInvestimentos.Api --urls http://localhost:5000

# (opcional) rodar a Console UI
dotnet run --project src/XpInvestimentos.ConsoleUI


- Swagger: <http://localhost:5000/swagger>  
- Console UI usa http://localhost:5000 como padrão (ajustável).



## Banco de Dados

- Provider: **SQLite** (data/database.db).  
- Criação do schema: Database.EnsureCreated() (sem migrações).  
- Relacionamento: **1 cliente → N carteiras** com *cascade delete*.



## Estrutura do Repositório


src/
  XpInvestimentos.Api/
    appsettings.json
    Program.cs
    Data/AppDbContext.cs
    Models/
    Repositories/
    Controllers/
  XpInvestimentos.ConsoleUI/
    Program.cs
docs/
  arquitetura.md



## Notas

- **Senha**: hashing SHA-256 simples (didático). Em produção → usar BCrypt/Argon2 com salt.  
- **Import JSON**: sempre cria novos registros (não faz merge).  
- **Swagger**: habilitado por padrão para facilitar testes.


