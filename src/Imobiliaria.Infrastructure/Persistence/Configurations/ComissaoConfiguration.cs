using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class ComissaoConfiguration : IEntityTypeConfiguration<Comissao>
{
    public void Configure(EntityTypeBuilder<Comissao> builder)
    {
        builder.ToTable("Comissao");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Percentual).HasColumnType("decimal(5,2)");
        builder.Property(c => c.ValorFixo).HasColumnType("decimal(14,2)");
        builder.Property(c => c.StatusPagamento).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Uma linha de Comissao por Contrato+Corretor — é assim que a divisão
        // de comissão entre corretores é representada (1:N a partir do Contrato).
        builder.HasOne<Contrato>().WithMany().HasForeignKey(c => c.ContratoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Corretor>().WithMany().HasForeignKey(c => c.CorretorId).OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Comissao_PercentualOuValor",
            "[Percentual] IS NOT NULL OR [ValorFixo] IS NOT NULL"));
    }
}
