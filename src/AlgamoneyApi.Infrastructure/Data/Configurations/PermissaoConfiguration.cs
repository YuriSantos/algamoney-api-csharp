using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class PermissaoConfiguration : IEntityTypeConfiguration<Permissao>
{
    public void Configure(EntityTypeBuilder<Permissao> builder)
    {
        builder.ToTable("permissao");

        builder.HasKey(p => p.Codigo);
        builder.Property(p => p.Codigo).HasColumnName("codigo");
        builder.Property(p => p.Descricao).HasColumnName("descricao").HasMaxLength(100).IsRequired();
    }
}
