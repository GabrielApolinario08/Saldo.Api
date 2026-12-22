# Saldo.Api

API backend do Saldo, uma aplicação de gestão financeira pessoal. O projeto usa ASP.NET Core Web API em .NET 10; PostgreSQL é o banco de dados definido para o produto.

Os requisitos iniciais e o contexto técnico estão em [`.agents/project-context.md`](.agents/project-context.md). As instruções para agentes de código estão em [`AGENTS.md`](AGENTS.md).

## PostgreSQL local

O projeto usa Entity Framework Core com o provedor Npgsql. Para iniciar o PostgreSQL em Docker:

1. Inicie o banco com `docker compose up -d` (o Compose usa valores padrão locais; se criar `.env`, ele fica ignorado pelo Git).
2. Execute a API com `dotnet run --project Saldo.Api`.

A API lê `ConnectionStrings:DefaultConnection` de `appsettings.Development.Local.json` (arquivo local ignorado pelo Git) ou da variável de ambiente `ConnectionStrings__DefaultConnection`. Configure o valor local para apontar a `localhost:5432`, com as credenciais definidas no Docker Compose. O `SaldoDbContext` está registrado no container de dependências. As tabelas serão adicionadas quando os modelos e migrações do domínio forem definidos.

Em desenvolvimento, a interface Swagger fica disponível em `http://localhost:5029/swagger` (ou na URL HTTPS exibida ao iniciar a API). O documento OpenAPI está em `/swagger/v1/swagger.json`.

Os valores padrão são apenas para desenvolvimento local. Não use essa senha em ambientes compartilhados ou de produção.
