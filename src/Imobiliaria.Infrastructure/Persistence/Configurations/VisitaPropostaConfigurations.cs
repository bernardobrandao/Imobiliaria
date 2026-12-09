using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class VisitaConfiguration : IEntityTypeConfiguration<Visita>
{
    public void Configure(EntityTypeBuilder<Visita> builder)
    {
        builder.ToTable("Visita");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();

        builder.Property(v => v.DataHora).IsRequired();
        builder.HasIndex(v => v.DataHora);
        builder.Property(v => v.Feedback).HasColumnType("nvarchar(max)");

        builder.HasOne<Imovel>().WithMany().HasForeignKey(v => v.ImovelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Cliente>().WithMany().HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Corretor>().WithMany().HasForeignKey(v => v.CorretorId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("Proposta");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Valor).HasColumnType("decimal(14,2)").IsRequired();
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.DataProposta).IsRequired();

        builder.HasOne<Imovel>().WithMany().HasForeignKey(p => p.ImovelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Cliente>().WithMany().HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Corretor>().WithMany().HasForeignKey(p => p.CorretorId).OnDelete(DeleteBehavior.Restrict);
    }
}
