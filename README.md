# Sistema de Imobiliária — Arquitetura

Clean Architecture em .NET 9 + SQL Server.

## Camadas

```
Imobiliaria.sln
├── src/
│   ├── Imobiliaria.Domain          → Entidades, Value Objects, regras de negócio puras.
│   │                                  Não referencia nenhum outro projeto nem pacote NuGet.
│   │
│   ├── Imobiliaria.Application     → Casos de uso (CQRS com MediatR), DTOs, validações
│   │                                  (FluentValidation), interfaces de repositório.
│   │                                  Referencia: Domain.
│   │
│   ├── Imobiliaria.Infrastructure  → EF Core (DbContext, Migrations, Configurations),
│   │                                  Identity, repositórios concretos, integrações externas
│   │                                  (WhatsApp, e-mail, geração de boleto).
│   │                                  Referencia: Application (implementa as interfaces dela).
│   │
│   └── Imobiliaria.API             → Controllers, autenticação JWT, Swagger, ponto de entrada.
│                                      Referencia: Application + Infrastructure.
│
└── tests/
    ├── Imobiliaria.Domain.Tests       → testes unitários de regras de negócio
    └── Imobiliaria.Application.Tests  → testes dos casos de uso (com mocks)
```

**Regra de dependência:** as setas de referência sempre apontam para dentro (API/Infra → Application → Domain). O Domain nunca sabe que EF Core ou ASP.NET existem — isso é o que permite trocar o banco ou a camada web sem tocar nas regras de negócio.

## Por que essas escolhas

- **MediatR (CQRS)**: separa comandos (`CriarImovelCommand`) de queries (`ListarImoveisDisponiveisQuery`). Facilita muito quando o sistema cresce e você tem relatórios/dashboards consultando dados de formas bem diferentes de como eles são escritos.
- **TPT (Table-Per-Type) para Contrato**: `ContratoVenda` e `ContratoLocacao` têm campos e regras bem diferentes (ver o modelo de dados) — herdar de uma classe base `Contrato` no domínio e mapear como TPT no EF Core evita duplicar campos comuns.
- **FluentValidation**: mantém a validação de entrada fora das entidades de domínio, como uma etapa explícita no pipeline do MediatR (`ValidationBehavior`).
- **Serilog**: logging estruturado — importante porque vocês precisam de auditoria de alterações (quem alterou o quê).
- **JWT + Identity**: como existem perfis diferentes (Admin, Financeiro, Administrativo, Corretor) com permissões granulares por recurso, JWT com claims customizadas é mais flexível que Roles simples do ASP.NET Identity puro.

## Como rodar (na sua máquina, com .NET SDK instalado)

```bash
# 1. Restaurar pacotes
dotnet restore

# 2. Criar a migration inicial (depois que as entidades e o DbContext existirem)
cd src/Imobiliaria.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Imobiliaria.API

# 3. Aplicar no banco
dotnet ef database update --startup-project ../Imobiliaria.API

# 4. Rodar a API
cd ../Imobiliaria.API
dotnet run
```

Ajuste a connection string em `appsettings.json` (ou melhor, em `dotnet user-secrets` para não versionar credenciais).

## Autenticação

O sistema usa JWT próprio (não o `UserManager` completo do ASP.NET Identity — só o `PasswordHasher` dele por baixo), porque o `Usuario` já é uma entidade rica do nosso domínio, não um `IdentityUser`.

**Primeiro acesso:** na primeira subida da API (depois de rodar `create-database.sql` ou as migrations, que já semeiam os 4 perfis), um usuário administrador é criado automaticamente:

```
E-mail: admin@imobiliaria.local
Senha:  Admin@123
```

⚠️ Troque essa senha assim que possível em produção — o log da aplicação avisa toda vez que esse seed roda.

**Fluxo:**
1. `POST /api/auth/login` com `{ "email": "...", "senha": "..." }` → retorna `{ token, expiraEm, ... }`
2. Use o token no header `Authorization: Bearer {token}` nos demais endpoints
3. `POST /api/usuarios` (requer perfil Administrador) cria os demais usuários da imobiliária

**Policies de autorização** já configuradas no `Program.cs`, baseadas na claim `perfil` do token: `Administrador` (acesso total) e `Financeiro` (Administrador ou Financeiro). Novas policies por perfil seguem o mesmo padrão.

## Próximos passos

1. Criar as entidades de domínio em C# dentro de `Imobiliaria.Domain/Entities` (baseado no `modelo-dados-imobiliaria.md`)
2. Configurar o `AppDbContext` e as `IEntityTypeConfiguration<T>` em `Infrastructure/Persistence`
3. Implementar o primeiro caso de uso (sugestão: cadastro de imóvel, já que é o ponto de partida do fluxo de negócio)
4. Gerar a migration inicial e validar o schema no SQL Server
