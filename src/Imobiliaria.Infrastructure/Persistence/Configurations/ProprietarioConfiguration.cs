using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class ProprietarioConfiguration : IEntityTypeConfiguration<Proprietario>
{
    public void Configure(EntityTypeBuilder<Proprietario> builder)
    {
        builder.ToTable("Proprietario");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Nome).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Telefone).HasMaxLength(20);
        builder.Property(p => p.CriadoEm).IsRequired();

        // Value Object Cpf: mapeado como coluna simples (Numero), com índice único.
        // Usamos OwnsOne porque Cpf.Criar() já garante que só CPFs válidos chegam aqui.
        builder.OwnsOne(p => p.Cpf, cpf =>
        {
            cpf.Property(c => c.Numero).HasColumnName("Cpf").HasMaxLength(14).IsRequired();
            cpf.HasIndex(c => c.Numero).IsUnique();
        });
    }
}
