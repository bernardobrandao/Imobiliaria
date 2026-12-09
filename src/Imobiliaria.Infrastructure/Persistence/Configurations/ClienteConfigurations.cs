using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Cliente");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Nome).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(200);
        builder.Property(c => c.Telefone).HasMaxLength(20);
        builder.Property(c => c.EstadoCivil).HasMaxLength(30);
        builder.Property(c => c.CriadoEm).IsRequired();

        builder.OwnsOne(c => c.Cpf, cpf =>
        {
            cpf.Property(v => v.Numero).HasColumnName("Cpf").HasMaxLength(14).IsRequired();
            cpf.HasIndex(v => v.Numero).IsUnique();
        });

        // Preferência é 1:1 opcional — mapeada como navegação de referência, não coleção.
        builder.HasOne(c => c.Preferencia)
            .WithOne()
            .HasForeignKey<ClientePreferencia>(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Preferencia).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(c => c.Documentos)
            .WithOne()
            .HasForeignKey(d => d.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Documentos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ClientePreferenciaConfiguration : IEntityTypeConfiguration<ClientePreferencia>
{
    public void Configure(EntityTypeBuilder<ClientePreferencia> builder)
    {
        builder.ToTable("ClientePreferencia");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Finalidade).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.FaixaPrecoMin).HasColumnType("decimal(14,2)");
        builder.Property(p => p.FaixaPrecoMax).HasColumnType("decimal(14,2)");
        builder.Property(p => p.Bairros).HasColumnType("nvarchar(max)");
        builder.Property(p => p.CaracteristicasDesejadas).HasColumnType("nvarchar(max)");
    }
}

public class ClienteDocumentoConfiguration : IEntityTypeConfiguration<ClienteDocumento>
{
    public void Configure(EntityTypeBuilder<ClienteDocumento> builder)
    {
        builder.ToTable("ClienteDocumento");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Tipo).HasMaxLength(50).IsRequired();
        builder.Property(d => d.CaminhoArquivo).HasMaxLength(500).IsRequired();
        builder.Property(d => d.DataUpload).IsRequired();
    }
}
