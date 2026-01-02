using Microsoft.EntityFrameworkCore;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Enums;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class LancamentoRepository : Repository<Lancamento>, ILancamentoRepository
{
    public LancamentoRepository(AlgamoneyDbContext context) : base(context)
    {
    }

    public override async Task<Lancamento?> GetByIdAsync(long id)
    {
        return await _dbSet
            .Include(l => l.Categoria)
            .Include(l => l.Pessoa)
            .FirstOrDefaultAsync(l => l.Codigo == id);
    }

    public async Task<(IEnumerable<Lancamento> Items, int TotalCount)> FiltrarAsync(
        string? descricao,
        DateTime? dataVencimentoDe,
        DateTime? dataVencimentoAte,
        int page,
        int size)
    {
        var query = _dbSet
            .Include(l => l.Categoria)
            .Include(l => l.Pessoa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(descricao))
        {
            query = query.Where(l => l.Descricao.ToLower().Contains(descricao.ToLower()));
        }

        if (dataVencimentoDe.HasValue)
        {
            query = query.Where(l => l.DataVencimento >= dataVencimentoDe.Value);
        }

        if (dataVencimentoAte.HasValue)
        {
            query = query.Where(l => l.DataVencimento <= dataVencimentoAte.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(l => l.DataVencimento)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<object> Items, int TotalCount)> ResumirAsync(
        string? descricao,
        DateTime? dataVencimentoDe,
        DateTime? dataVencimentoAte,
        int page,
        int size)
    {
        var query = _dbSet
            .Include(l => l.Categoria)
            .Include(l => l.Pessoa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(descricao))
        {
            query = query.Where(l => l.Descricao.ToLower().Contains(descricao.ToLower()));
        }

        if (dataVencimentoDe.HasValue)
        {
            query = query.Where(l => l.DataVencimento >= dataVencimentoDe.Value);
        }

        if (dataVencimentoAte.HasValue)
        {
            query = query.Where(l => l.DataVencimento <= dataVencimentoAte.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(l => l.DataVencimento)
            .Skip(page * size)
            .Take(size)
            .Select(l => new
            {
                l.Codigo,
                l.Descricao,
                l.DataVencimento,
                l.DataPagamento,
                l.Valor,
                l.Tipo,
                Categoria = l.Categoria.Nome,
                Pessoa = l.Pessoa.Nome
            })
            .ToListAsync();

        return (items.Cast<object>(), totalCount);
    }

    public async Task<IEnumerable<Lancamento>> FindVencidosAsync(DateTime data)
    {
        return await _dbSet
            .Include(l => l.Pessoa)
            .Where(l => l.DataVencimento <= data && l.DataPagamento == null)
            .ToListAsync();
    }

    public async Task<IEnumerable<object>> EstatisticasPorCategoriaAsync(DateTime mesReferencia)
    {
        var primeiroDia = new DateTime(mesReferencia.Year, mesReferencia.Month, 1);
        var ultimoDia = primeiroDia.AddMonths(1).AddDays(-1);

        return await _dbSet
            .Where(l => l.DataVencimento >= primeiroDia && l.DataVencimento <= ultimoDia)
            .GroupBy(l => l.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(l => l.Valor)
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<object>> EstatisticasPorDiaAsync(DateTime mesReferencia)
    {
        var primeiroDia = new DateTime(mesReferencia.Year, mesReferencia.Month, 1);
        var ultimoDia = primeiroDia.AddMonths(1).AddDays(-1);

        return await _dbSet
            .Where(l => l.DataVencimento >= primeiroDia && l.DataVencimento <= ultimoDia)
            .GroupBy(l => new { l.Tipo, Dia = l.DataVencimento.Date })
            .Select(g => new
            {
                g.Key.Tipo,
                g.Key.Dia,
                Total = g.Sum(l => l.Valor)
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<object>> EstatisticasPorPessoaAsync(DateTime inicio, DateTime fim)
    {
        return await _dbSet
            .Include(l => l.Pessoa)
            .Where(l => l.DataVencimento >= inicio && l.DataVencimento <= fim)
            .GroupBy(l => new { l.Tipo, l.Pessoa })
            .Select(g => new
            {
                g.Key.Tipo,
                g.Key.Pessoa,
                Total = g.Sum(l => l.Valor)
            })
            .ToListAsync();
    }
}
