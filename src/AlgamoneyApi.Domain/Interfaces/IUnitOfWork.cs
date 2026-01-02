namespace AlgamoneyApi.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoriaRepository Categorias { get; }
    IPessoaRepository Pessoas { get; }
    ILancamentoRepository Lancamentos { get; }
    IUsuarioRepository Usuarios { get; }
    IEstadoRepository Estados { get; }
    ICidadeRepository Cidades { get; }

    Task<int> SaveChangesAsync();
}
