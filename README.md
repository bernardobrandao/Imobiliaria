# Sistema de Imobiliária — Arquitetura

Clean Architecture em .NET 9 + SQL Server.

**Regra de dependência:** as setas de referência sempre apontam para dentro (API/Infra → Application → Domain). O Domain nunca sabe que EF Core ou ASP.NET existem — isso é o que permite trocar o banco ou a camada web sem tocar nas regras de negócio.

## Autenticação

O sistema usa JWT próprio (não o `UserManager` completo do ASP.NET Identity — só o `PasswordHasher` dele por baixo), porque o `Usuario` já é uma entidade rica do nosso domínio, não um `IdentityUser`.


**Fluxo:**
1. `POST /api/auth/login` com `{ "email": "...", "senha": "..." }` → retorna `{ token, expiraEm, ... }`
2. Use o token no header `Authorization: Bearer {token}` nos demais endpoints
3. `POST /api/usuarios` (requer perfil Administrador) cria os demais usuários da imobiliária

**Policies de autorização** já configuradas no `Program.cs`, baseadas na claim `perfil` do token: `Administrador` (acesso total) e `Financeiro` (Administrador ou Financeiro). Novas policies por perfil seguem o mesmo padrão.

## Ainda faltando

1. Criar as entidades de domínio em C# dentro de `Imobiliaria.Domain/Entities` (baseado no `modelo-dados-imobiliaria.md`)
2. Configurar o `AppDbContext` e as `IEntityTypeConfiguration<T>` em `Infrastructure/Persistence`
3. Implementar o primeiro caso de uso (sugestão: cadastro de imóvel, já que é o ponto de partida do fluxo de negócio)
4. Gerar a migration inicial e validar o schema no SQL Server
