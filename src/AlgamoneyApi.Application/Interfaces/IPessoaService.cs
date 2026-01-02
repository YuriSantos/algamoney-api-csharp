using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Application.Interfaces;

public interface IPessoaService
{
    Task<Pessoa?> GetByIdAsync(long id);
    Task<PagedResultDto<Pessoa>> FindByNomeAsync(string? nome, int page, int size);
    Task<Pessoa> SalvarAsync(Pessoa pessoa);
    Task<Pessoa> AtualizarAsync(long codigo, Pessoa pessoa);
    Task DeletarAsync(long codigo);
    Task AtualizarPropriedadeAtivoAsync(long codigo, bool ativo);
}
