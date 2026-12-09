using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class BoletoConfiguration : IEntityTypeConfiguration<Boleto>
{
    public void Configure(EntityTypeBuilder<Boleto> builder)
    {
        builder.ToTable("Boleto");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(b => b.Competencia).HasMaxLength(7).IsRequired();
        builder.Property(b => b.Valor).HasColumnType("decimal(14,2)").IsRequired();
        builder.Property(b => b.DataVencimento).IsRequired();
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.DataVencimento);
        builder.Property(b => b.Multa).HasColumnType("decimal(14,2)");
        builder.Property(b => b.Juros).HasColumnType("decimal(14,2)");
        builder.Property(b => b.LinhaDigitavel).HasMaxLength(100);

        // FK aponta para ContratoLocacao (não para o Contrato base) — só locação gera boleto.
        builder.HasOne<ContratoLocacao>()
            .WithMany()
            .HasForeignKey(b => b.ContratoLocacaoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class RepasseProprietarioConfiguration : IEntityTypeConfiguration<RepasseProprietario>
{
    public void Configure(EntityTypeBuilder<RepasseProprietario> builder)
    {
        builder.ToTable("RepasseProprietario");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Valor).HasColumnType("decimal(14,2)").IsRequired();
        builder.Property(r => r.FormaPagamento).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasOne<Boleto>().WithMany().HasForeignKey(r => r.BoletoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Proprietario>().WithMany().HasForeignKey(r => r.ProprietarioId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ContaPagarConfiguration : IEntityTypeConfiguration<ContaPagar>
{
    public void Configure(EntityTypeBuilder<ContaPagar> builder)
    {
        builder.ToTable("ContaPagar");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Categoria).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(c => c.Descricao).HasMaxLength(200);
        builder.Property(c => c.Valor).HasColumnType("decimal(14,2)").IsRequired();
        builder.Property(c => c.DataVencimento).IsRequired();

        builder.HasOne<Imovel>().WithMany().HasForeignKey(c => c.ImovelId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(c => c.EstaPaga); // calculado, não é coluna
    }
}
