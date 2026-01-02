using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Configurations;

public class LancamentoConfiguration : IEntityTypeConfiguration<Lancamento>
{
    public void Configure(EntityTypeBuilder<Lancamento> builder)
    {
        builder.ToTable("lancamento");

        builder.HasKey(l => l.Codigo);
        builder.Property(l => l.Codigo).HasColumnName("codigo");
        builder.Property(l => l.Descricao).HasColumnName("descricao").HasMaxLength(100).IsRequired();
        builder.Property(l => l.DataVencimento).HasColumnName("data_vencimento").IsRequired();
        builder.Property(l => l.DataPagamento).HasColumnName("data_pagamento");
        builder.Property(l => l.Valor).HasColumnName("valor").HasPrecision(18, 2).IsRequired();
        builder.Property(l => l.Observacao).HasColumnName("observacao").HasMaxLength(500);
        builder.Property(l => l.Tipo).HasColumnName("tipo").HasConversion<string>().IsRequired();
        builder.Property(l => l.Anexo).HasColumnName("anexo").HasMaxLength(200);
        builder.Property(l => l.CategoriaCodigo).HasColumnName("codigo_categoria");
        builder.Property(l => l.PessoaCodigo).HasColumnName("codigo_pessoa");

        builder.Ignore(l => l.UrlAnexo);

        builder.HasOne(l => l.Categoria)
            .WithMany()
            .HasForeignKey(l => l.CategoriaCodigo)
            .IsRequired();

        builder.HasOne(l => l.Pessoa)
            .WithMany()
            .HasForeignKey(l => l.PessoaCodigo)
            .IsRequired();
    }
}
