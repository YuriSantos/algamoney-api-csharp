using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.ToTable("pessoa");

        builder.HasKey(p => p.Codigo);
        builder.Property(p => p.Codigo).HasColumnName("codigo");
        builder.Property(p => p.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(p => p.Ativo).HasColumnName("ativo");

        builder.OwnsOne(p => p.Endereco, endereco =>
        {
            endereco.Property(e => e.Logradouro).HasColumnName("logradouro").HasMaxLength(100);
            endereco.Property(e => e.Numero).HasColumnName("numero").HasMaxLength(20);
            endereco.Property(e => e.Complemento).HasColumnName("complemento").HasMaxLength(50);
            endereco.Property(e => e.Bairro).HasColumnName("bairro").HasMaxLength(50);
            endereco.Property(e => e.Cep).HasColumnName("cep").HasMaxLength(10);
            endereco.Property(e => e.CidadeCodigo).HasColumnName("codigo_cidade");

            endereco.HasOne(e => e.Cidade)
                .WithMany()
                .HasForeignKey(e => e.CidadeCodigo);
        });

        builder.HasMany(p => p.Contatos)
            .WithOne(c => c.Pessoa)
            .HasForeignKey(c => c.PessoaCodigo)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
