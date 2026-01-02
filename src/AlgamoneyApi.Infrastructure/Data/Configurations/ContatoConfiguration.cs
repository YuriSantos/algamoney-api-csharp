using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class ContatoConfiguration : IEntityTypeConfiguration<Contato>
{
    public void Configure(EntityTypeBuilder<Contato> builder)
    {
        builder.ToTable("contato");

        builder.HasKey(c => c.Codigo);
        builder.Property(c => c.Codigo).HasColumnName("codigo");
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Telefone).HasColumnName("telefone").HasMaxLength(20);
        builder.Property(c => c.PessoaCodigo).HasColumnName("codigo_pessoa");
    }
}
