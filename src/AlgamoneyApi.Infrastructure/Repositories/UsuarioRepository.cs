using Microsoft.EntityFrameworkCore;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;

namespace AlgamoneyApi.Infrastructure.Repositories;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AlgamoneyDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> FindByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Permissoes)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<Usuario>> FindByPermissaoAsync(string permissao)
    {
        return await _dbSet
            .Include(u => u.Permissoes)
            .Where(u => u.Permissoes.Any(p => p.Descricao == permissao))
            .ToListAsync();
    }
}
