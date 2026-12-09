using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class ContratoConfiguration : IEntityTypeConfiguration<Contrato>
{
    public void Configure(EntityTypeBuilder<Contrato> builder)
    {
        // TPT: tabela base "Contrato" com os campos comuns. ContratoVenda e ContratoLocacao
        // (configurados abaixo) viram tabelas próprias ligadas por PK/FK compartilhado.
        builder.ToTable("Contrato");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(c => c.ValorNegociado).HasColumnType("decimal(14,2)").IsRequired();
        builder.Property(c => c.DataInicio).IsRequired();
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasIndex(c => c.Status);
        builder.Property(c => c.CaminhoContratoPdf).HasMaxLength(500);
        builder.Property(c => c.CriadoEm).IsRequired();

        builder.HasOne<Imovel>().WithMany().HasForeignKey(c => c.ImovelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => c.ImovelId);
        builder.HasOne<Cliente>().WithMany().HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);

        // Discriminador de tipo (Venda/Locacao) — o EF já resolve isso via TPT
        // usando qual das duas tabelas filhas tem uma linha com o mesmo Id.
        builder.UseTptMappingStrategy();
    }
}

public class ContratoVendaConfiguration : IEntityTypeConfiguration<ContratoVenda>
{
    public void Configure(EntityTypeBuilder<ContratoVenda> builder)
    {
        builder.ToTable("ContratoVenda");

        builder.Property(c => c.FormaPagamento).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(c => c.DataAssinaturaArras);
        builder.Property(c => c.EtapaAtual).HasConversion<string>().HasMaxLength(30).IsRequired();
    }
}

public class ContratoLocacaoConfiguration : IEntityTypeConfiguration<ContratoLocacao>
{
    public void Configure(EntityTypeBuilder<ContratoLocacao> builder)
    {
        builder.ToTable("ContratoLocacao");

        builder.Property(c => c.TipoGarantia).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(c => c.DiaVencimento).IsRequired();
        builder.Property(c => c.IndiceReajuste).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(c => c.DataProximoReajuste);
        builder.Property(c => c.RenovacaoTipo).HasConversion<string?>().HasMaxLength(20);
        builder.Property(c => c.DataRescisao);
        builder.Property(c => c.MotivoRescisao).HasColumnType("nvarchar(max)");
    }
}
