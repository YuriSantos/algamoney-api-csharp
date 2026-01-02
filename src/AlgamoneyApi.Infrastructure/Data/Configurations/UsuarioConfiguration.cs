using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");

        builder.HasKey(u => u.Codigo);
        builder.Property(u => u.Codigo).HasColumnName("codigo");
        builder.Property(u => u.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
        builder.Property(u => u.Senha).HasColumnName("senha").HasMaxLength(200).IsRequired();

        builder.HasMany(u => u.Permissoes)
            .WithMany(p => p.Usuarios)
            .UsingEntity<Dictionary<string, object>>(
                "usuario_permissao",
                j => j.HasOne<Permissao>().WithMany().HasForeignKey("codigo_permissao"),
                j => j.HasOne<Usuario>().WithMany().HasForeignKey("codigo_usuario"),
                j =>
                {
                    j.HasKey("codigo_usuario", "codigo_permissao");
                    j.ToTable("usuario_permissao");
                });
    }
}
