using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class CidadeConfiguration : IEntityTypeConfiguration<Cidade>
{
    public void Configure(EntityTypeBuilder<Cidade> builder)
    {
        builder.ToTable("cidade");

        builder.HasKey(c => c.Codigo);
        builder.Property(c => c.Codigo).HasColumnName("codigo");
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(50).IsRequired();
        builder.Property(c => c.EstadoCodigo).HasColumnName("codigo_estado");
    }
}
