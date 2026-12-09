using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class CorretorConfiguration : IEntityTypeConfiguration<Corretor>
{
    public void Configure(EntityTypeBuilder<Corretor> builder)
    {
        builder.ToTable("Corretor");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Nome).HasMaxLength(150).IsRequired();
        builder.Property(c => c.TipoVinculo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(c => c.PercentualComissaoPadrao).HasColumnType("decimal(5,2)");
        builder.Property(c => c.CriadoEm).IsRequired();
    }
}
