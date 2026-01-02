using Microsoft.EntityFrameworkCore;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class CidadeRepository : Repository<Cidade>, ICidadeRepository
{
    public CidadeRepository(AlgamoneyDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Cidade>> FindByEstadoAsync(long estadoCodigo)
    {
        return await _dbSet
            .Where(c => c.EstadoCodigo == estadoCodigo)
            .ToListAsync();
    }
}
