using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class EstadoRepository : Repository<Estado>, IEstadoRepository
{
    public EstadoRepository(AlgamoneyDbContext context) : base(context)
    {
    }
}
