using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AlgamoneyDbContext _context;
    private ICategoriaRepository? _categorias;
    private IPessoaRepository? _pessoas;
    private ILancamentoRepository? _lancamentos;
    private IUsuarioRepository? _usuarios;
    private IEstadoRepository? _estados;
    private ICidadeRepository? _cidades;

    public UnitOfWork(AlgamoneyDbContext context)
    {
        _context = context;
    }

    public ICategoriaRepository Categorias => _categorias ??= new CategoriaRepository(_context);
    public IPessoaRepository Pessoas => _pessoas ??= new PessoaRepository(_context);
    public ILancamentoRepository Lancamentos => _lancamentos ??= new LancamentoRepository(_context);
    public IUsuarioRepository Usuarios => _usuarios ??= new UsuarioRepository(_context);
    public IEstadoRepository Estados => _estados ??= new EstadoRepository(_context);
    public ICidadeRepository Cidades => _cidades ??= new CidadeRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
