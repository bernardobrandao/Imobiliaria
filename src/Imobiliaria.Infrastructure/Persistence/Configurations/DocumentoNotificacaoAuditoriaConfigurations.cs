using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Imobiliaria.Infrastructure.Persistence.Configurations;

public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("Documento");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.EntidadeTipo).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(d => d.TipoDocumento).HasMaxLength(50).IsRequired();
        builder.Property(d => d.CaminhoArquivo).HasMaxLength(500).IsRequired();
        builder.Property(d => d.DataUpload).IsRequired();

        // Polimórfico (Imovel ou Cliente) — sem FK real no banco, só índice composto.
        // A integridade referencial aqui é responsabilidade da Application layer.
        builder.HasIndex(d => new { d.EntidadeTipo, d.EntidadeId });
    }
}

public class NotificacaoConfiguration : IEntityTypeConfiguration<Notificacao>
{
    public void Configure(EntityTypeBuilder<Notificacao> builder)
    {
        builder.ToTable("Notificacao");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).ValueGeneratedNever();

        builder.Property(n => n.Tipo).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(n => n.Canal).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(n => n.DestinatarioTipo).HasMaxLength(20).IsRequired();
        builder.Property(n => n.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasIndex(n => n.Status);
    }
}

public class LogAuditoriaConfiguration : IEntityTypeConfiguration<LogAuditoria>
{
    public void Configure(EntityTypeBuilder<LogAuditoria> builder)
    {
        builder.ToTable("LogAuditoria");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();

        builder.Property(l => l.Entidade).HasMaxLength(100).IsRequired();
        builder.Property(l => l.Acao).HasMaxLength(20).IsRequired();
        builder.Property(l => l.ValoresAnteriores).HasColumnType("nvarchar(max)");
        builder.Property(l => l.ValoresNovos).HasColumnType("nvarchar(max)");
        builder.Property(l => l.DataHora).IsRequired();
        builder.HasIndex(l => new { l.Entidade, l.EntidadeId });

        builder.HasOne<Usuario>().WithMany().HasForeignKey(l => l.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
