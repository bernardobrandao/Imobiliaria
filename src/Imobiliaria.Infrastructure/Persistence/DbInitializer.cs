using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Infrastructure.Persistence;

public static class DbInitializer
{
    private const string EmailAdminPadrao = "admin@imobiliaria.local";
    private const string SenhaAdminPadrao = "Admin@123";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher, ILogger logger)
    {
        var jaExisteUsuario = await db.Usuarios.AnyAsync();
        if (jaExisteUsuario) return;

        var perfilAdmin = await db.Perfis.FirstOrDefaultAsync(p => p.Nome == "Administrador");
        if (perfilAdmin is null)
        {
            logger.LogWarning(
                "Perfil 'Administrador' não encontrado — rode o script create-database.sql (ou a migration) antes de subir a API.");
            return;
        }

        var senhaHash = hasher.Hash(SenhaAdminPadrao);
        var admin = Usuario.Criar("Administrador", EmailAdminPadrao, senhaHash, perfilAdmin.Id);

        db.Usuarios.Add(admin);
        await db.SaveChangesAsync();

        logger.LogWarning(
            "Usuário administrador inicial criado: {Email} / senha padrão {Senha} — TROQUE essa senha em produção.",
            EmailAdminPadrao, SenhaAdminPadrao);
    }
}
