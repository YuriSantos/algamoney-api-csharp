using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Application.Interfaces;

public interface ILancamentoService
{
    Task<Lancamento?> GetByIdAsync(long id);
    Task<PagedResultDto<Lancamento>> FiltrarAsync(LancamentoFilterDto filtro, int page, int size);
    Task<PagedResultDto<object>> ResumirAsync(LancamentoFilterDto filtro, int page, int size);
    Task<Lancamento> SalvarAsync(Lancamento lancamento);
    Task<Lancamento> AtualizarAsync(long codigo, Lancamento lancamento);
    Task DeletarAsync(long codigo);
    Task<IEnumerable<object>> EstatisticasPorCategoriaAsync(DateTime mesReferencia);
    Task<IEnumerable<object>> EstatisticasPorDiaAsync(DateTime mesReferencia);
    Task<IEnumerable<object>> EstatisticasPorPessoaAsync(DateTime inicio, DateTime fim);
    Task<byte[]> RelatorioPorPessoaAsync(DateTime inicio, DateTime fim);
}
