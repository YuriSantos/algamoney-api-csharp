using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Domain.Interfaces;

public interface ICidadeRepository : IRepository<Cidade>
{
    Task<IEnumerable<Cidade>> FindByEstadoAsync(long estadoCodigo);
}
