using Imobiliaria.Domain.Entities;
using Imobiliaria.Infrastructure.Persistence.JoinEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class ImovelConfiguration : IEntityTypeConfiguration<Imovel>
{
    public void Configure(EntityTypeBuilder<Imovel> builder)
    {
        builder.ToTable("Imovel");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        builder.Property(i => i.Tipo).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(i => i.Finalidade).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.HasIndex(i => i.Status);
        builder.HasIndex(i => i.Finalidade);

        builder.Property(i => i.Metragem).HasColumnType("decimal(10,2)");
        builder.Property(i => i.ValorVenda).HasColumnType("decimal(14,2)");
        builder.Property(i => i.ValorAluguel).HasColumnType("decimal(14,2)");
        builder.Property(i => i.ValorCondominio).HasColumnType("decimal(14,2)");
        builder.Property(i => i.ValorIptu).HasColumnType("decimal(14,2)");
        builder.Property(i => i.Composicao).HasColumnType("nvarchar(max)");
        builder.Property(i => i.Matricula).HasMaxLength(50);
        builder.Property(i => i.CriadoEm).IsRequired();

        // Value Object Endereco, mapeado para colunas com prefixo "Endereco" (bate com o SQL manual)
        builder.OwnsOne(i => i.Endereco, endereco =>
        {
            endereco.Property(e => e.Logradouro).HasColumnName("EnderecoLogradouro").HasMaxLength(200).IsRequired();
            endereco.Property(e => e.Numero).HasColumnName("EnderecoNumero").HasMaxLength(20);
            endereco.Property(e => e.Complemento).HasColumnName("EnderecoComplemento").HasMaxLength(100);
            endereco.Property(e => e.Bairro).HasColumnName("EnderecoBairro").HasMaxLength(100).IsRequired();
            endereco.Property(e => e.Cidade).HasColumnName("EnderecoCidade").HasMaxLength(100).IsRequired();
            endereco.Property(e => e.Uf).HasColumnName("EnderecoUf").HasMaxLength(2).IsRequired();
            endereco.Property(e => e.Cep).HasColumnName("EnderecoCep").HasMaxLength(9).IsRequired();
        });

        builder.HasMany(i => i.Fotos)
            .WithOne()
            .HasForeignKey(f => f.ImovelId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(i => i.Fotos).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(i => i.Videos)
            .WithOne()
            .HasForeignKey(v => v.ImovelId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(i => i.Videos).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(i => i.Portais)
            .WithOne()
            .HasForeignKey(p => p.ImovelId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(i => i.Portais).UsePropertyAccessMode(PropertyAccessMode.Field);

        // ProprietarioIds e CorretorIds (List<Guid>) NÃO são mapeados aqui.
        // São ignorados pelo EF Core e sincronizados manualmente pelo ImovelRepository
        // com as tabelas ImovelProprietario/ImovelCorretor (ver JoinEntities + ImovelRepository).
        builder.Ignore(i => i.ProprietarioIds);
        builder.Ignore(i => i.CorretorIds);
    }
}

public class ImovelFotoConfiguration : IEntityTypeConfiguration<ImovelFoto>
{
    public void Configure(EntityTypeBuilder<ImovelFoto> builder)
    {
        builder.ToTable("ImovelFoto");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedNever();
        builder.Property(f => f.Url).HasMaxLength(500).IsRequired();
    }
}

public class ImovelVideoConfiguration : IEntityTypeConfiguration<ImovelVideo>
{
    public void Configure(EntityTypeBuilder<ImovelVideo> builder)
    {
        builder.ToTable("ImovelVideo");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();
        builder.Property(v => v.Url).HasMaxLength(500).IsRequired();
    }
}

public class ImovelPortalConfiguration : IEntityTypeConfiguration<ImovelPortal>
{
    public void Configure(EntityTypeBuilder<ImovelPortal> builder)
    {
        builder.ToTable("ImovelPortal");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Portal).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Status).HasMaxLength(20).IsRequired();
    }
}

public class ImovelProprietarioRowConfiguration : IEntityTypeConfiguration<ImovelProprietarioRow>
{
    public void Configure(EntityTypeBuilder<ImovelProprietarioRow> builder)
    {
        builder.ToTable("ImovelProprietario");
        builder.HasKey(r => new { r.ImovelId, r.ProprietarioId });
    }
}

public class ImovelCorretorRowConfiguration : IEntityTypeConfiguration<ImovelCorretorRow>
{
    public void Configure(EntityTypeBuilder<ImovelCorretorRow> builder)
    {
        builder.ToTable("ImovelCorretor");
        builder.HasKey(r => new { r.ImovelId, r.CorretorId });
    }
}
