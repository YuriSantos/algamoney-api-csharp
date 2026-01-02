namespace AlgamoneyApi.Domain.Entities;

public class Permissao
{
    public long Codigo { get; set; }
    public string Descricao { get; set; } = string.Empty;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
