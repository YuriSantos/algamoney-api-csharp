using Microsoft.EntityFrameworkCore;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class PessoaRepository : Repository<Pessoa>, IPessoaRepository
{
    public PessoaRepository(AlgamoneyDbContext context) : base(context)
    {
    }

    public override async Task<Pessoa?> GetByIdAsync(long id)
    {
        return await _dbSet
            .Include(p => p.Contatos)
            .Include(p => p.Endereco.Cidade)
                .ThenInclude(c => c!.Estado)
            .FirstOrDefaultAsync(p => p.Codigo == id);
    }

    public async Task<(IEnumerable<Pessoa> Items, int TotalCount)> FindByNomeAsync(string? nome, int page, int size)
    {
        var query = _dbSet
            .Include(p => p.Contatos)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            query = query.Where(p => p.Nome.Contains(nome));
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.Nome)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return (items, totalCount);
    }
}
