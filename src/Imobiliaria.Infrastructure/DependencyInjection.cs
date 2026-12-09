using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Interfaces;
using Imobiliaria.Infrastructure.Persistence;
using Imobiliaria.Infrastructure.Repositories;
using Imobiliaria.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Imobiliaria.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(DependencyInjection).Assembly.FullName)));

        services.AddScoped<IImovelRepository, ImovelRepository>();
        services.AddScoped<IProprietarioRepository, ProprietarioRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<ICorretorRepository, CorretorRepository>();
        services.AddScoped<IVisitaRepository, VisitaRepository>();
        services.AddScoped<IContratoLocacaoRepository, ContratoLocacaoRepository>();
        services.AddScoped<IContratoVendaRepository, ContratoVendaRepository>();
        services.AddScoped<IBoletoRepository, BoletoRepository>();
        services.AddScoped<IRepasseProprietarioRepository, RepasseProprietarioRepository>();
        services.AddScoped<IPropostaRepository, PropostaRepository>();
        services.AddScoped<IComissaoRepository, ComissaoRepository>();
        services.AddScoped<INotificacaoRepository, NotificacaoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IRelatorioQueryService, RelatorioQueryService>();
        services.AddScoped<INotificacaoSender, NotificacaoSenderService>();
        // demais repositórios (ContaPagar, Documento...) seguem o mesmo padrão

        return services;
    }
}
