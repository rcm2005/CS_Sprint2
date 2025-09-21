
# Arquitetura – XP Investimentos (C# / .NET 8)

Este documento descreve a arquitetura do sistema **XpInvestimentos**, abordando camadas, fluxo de dados e principais decisões técnicas.



## Camadas Principais

1. **API Web (ASP.NET Core 8)**  
   - Responsável por expor endpoints REST.  
   - Controllers: AuthController, ClientsController, PortfoliosController, FilesController.  
   - Autenticação via **JWT**.  
   - Documentação via **Swagger**.

2. **Persistência (Entity Framework Core / SQLite)**  
   - AppDbContext gerencia entidades e relacionamentos.  
   - Entidades: Client, Portfolio, User.  
   - Repositório genérico + PortfolioRepository especializado.  
   - Schema criado com Database.EnsureCreated() (sem migrações).

3. **Console UI**  
   - Interface textual para interação com a API.  
   - Menu simples: login, CRUD, export/import.  
   - Consome endpoints via HTTP (porta padrão 5000).

---

## Fluxo de Dados (Mermaid)

mermaid
flowchart TD
  subgraph UI[Console UI]
    U1[Login] --> U2[Menu Principal]
    U2 --> U3[Gerenciar Clientes/Carteiras]
    U2 --> U4[Importar/Exportar Arquivos]
  end

  subgraph API[API ASP.NET Core]
    C1[AuthController] --> DBU[(User)]
    C2[ClientsController] --> DBC[(Client)]
    C3[PortfoliosController] --> DBP[(Portfolio)]
    C4[FilesController] --> DBC & DBP
  end

  UI -->|HTTP| API
  API --> DB[(SQLite)]




## Decisões Técnicas

- **JWT**: protege recursos; usuários se registram, fazem login e recebem token.  
- **Segurança**: senhas com SHA-256 simples (didático).  
- **Banco**: SQLite armazenado em data/database.db.  
- **Export/Import**: snapshots completos (JSON/TXT); import sempre gera novos registros.  
- **Cascade delete**: remover cliente exclui todas as carteiras associadas.



## Melhorias Futuras

- Para produção: substituir SHA-256 por **BCrypt/Argon2**.  
- Melhorar importação (fazer *merge* em vez de apenas inserir).  
- Usar migrações EF em vez de EnsureCreated().  
- Garantir criação automática da pasta data/ em runtime.
