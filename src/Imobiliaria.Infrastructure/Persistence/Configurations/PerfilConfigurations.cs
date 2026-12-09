using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("Perfil");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Nome).HasMaxLength(50).IsRequired();
        builder.HasIndex(p => p.Nome).IsUnique();
        builder.Property(p => p.Descricao).HasMaxLength(200);

        builder.HasMany(p => p.Permissoes)
            .WithOne()
            .HasForeignKey(pp => pp.PerfilId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Permissoes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class PerfilPermissaoConfiguration : IEntityTypeConfiguration<PerfilPermissao>
{
    public void Configure(EntityTypeBuilder<PerfilPermissao> builder)
    {
        builder.ToTable("PerfilPermissao");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Recurso).HasMaxLength(100).IsRequired();
        builder.HasIndex(p => new { p.PerfilId, p.Recurso }).IsUnique();
    }
}
