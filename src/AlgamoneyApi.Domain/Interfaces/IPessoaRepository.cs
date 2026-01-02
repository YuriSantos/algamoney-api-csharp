using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Domain.Interfaces;

public interface IPessoaRepository : IRepository<Pessoa>
{
    Task<(IEnumerable<Pessoa> Items, int TotalCount)> FindByNomeAsync(string? nome, int page, int size);
}
