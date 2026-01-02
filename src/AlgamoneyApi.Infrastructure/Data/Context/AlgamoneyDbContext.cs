using Microsoft.EntityFrameworkCore;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Data.Context;

public class AlgamoneyDbContext : DbContext
{
    public AlgamoneyDbContext(DbContextOptions<AlgamoneyDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Contato> Contatos => Set<Contato>();
    public DbSet<Lancamento> Lancamentos => Set<Lancamento>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Permissao> Permissoes => Set<Permissao>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<Cidade> Cidades => Set<Cidade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlgamoneyDbContext).Assembly);
    }
}
