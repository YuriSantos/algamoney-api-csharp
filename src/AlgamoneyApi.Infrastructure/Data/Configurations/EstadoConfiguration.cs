using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class EstadoConfiguration : IEntityTypeConfiguration<Estado>
{
    public void Configure(EntityTypeBuilder<Estado> builder)
    {
        builder.ToTable("estado");

        builder.HasKey(e => e.Codigo);
        builder.Property(e => e.Codigo).HasColumnName("codigo");
        builder.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(50).IsRequired();

        builder.HasMany(e => e.Cidades)
            .WithOne(c => c.Estado)
            .HasForeignKey(c => c.EstadoCodigo);
    }
}
