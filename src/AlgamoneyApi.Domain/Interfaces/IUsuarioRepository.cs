using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Domain.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> FindByEmailAsync(string email);
    Task<IEnumerable<Usuario>> FindByPermissaoAsync(string permissao);
}
