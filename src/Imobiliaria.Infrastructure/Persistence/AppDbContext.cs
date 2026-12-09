using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure.Persistence.JoinEntities;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<LogAuditoria> LogsAuditoria => Set<LogAuditoria>();

    public DbSet<Proprietario> Proprietarios => Set<Proprietario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Corretor> Corretores => Set<Corretor>();

    public DbSet<Imovel> Imoveis => Set<Imovel>();
    internal DbSet<ImovelProprietarioRow> ImovelProprietarios => Set<ImovelProprietarioRow>();
    internal DbSet<ImovelCorretorRow> ImovelCorretores => Set<ImovelCorretorRow>();
    public DbSet<Visita> Visitas => Set<Visita>();
    public DbSet<Proposta> Propostas => Set<Proposta>();

    // TPT: consultar Contratos traz a base; para os campos específicos, consultar
    // ContratosVenda / ContratosLocacao (ou usar .OfType<T>() a partir de Contratos).
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<ContratoVenda> ContratosVenda => Set<ContratoVenda>();
    public DbSet<ContratoLocacao> ContratosLocacao => Set<ContratoLocacao>();

    public DbSet<Comissao> Comissoes => Set<Comissao>();
    public DbSet<Boleto> Boletos => Set<Boleto>();
    public DbSet<RepasseProprietario> Repasses => Set<RepasseProprietario>();
    public DbSet<ContaPagar> ContasPagar => Set<ContaPagar>();

    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas as classes IEntityTypeConfiguration<T> deste assembly de uma vez
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
