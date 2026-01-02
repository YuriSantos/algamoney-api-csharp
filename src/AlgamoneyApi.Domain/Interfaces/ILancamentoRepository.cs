using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Domain.Interfaces;

public interface ILancamentoRepository : IRepository<Lancamento>
{
    Task<(IEnumerable<Lancamento> Items, int TotalCount)> FiltrarAsync(
        string? descricao,
        DateTime? dataVencimentoDe,
        DateTime? dataVencimentoAte,
        int page,
        int size);

    Task<(IEnumerable<object> Items, int TotalCount)> ResumirAsync(
        string? descricao,
        DateTime? dataVencimentoDe,
        DateTime? dataVencimentoAte,
        int page,
        int size);

    Task<IEnumerable<Lancamento>> FindVencidosAsync(DateTime data);

    Task<IEnumerable<object>> EstatisticasPorCategoriaAsync(DateTime mesReferencia);
    Task<IEnumerable<object>> EstatisticasPorDiaAsync(DateTime mesReferencia);
    Task<IEnumerable<object>> EstatisticasPorPessoaAsync(DateTime inicio, DateTime fim);
}
