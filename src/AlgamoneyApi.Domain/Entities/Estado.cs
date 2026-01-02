namespace AlgamoneyApi.Domain.Entities;

public class Estado
{
    public long Codigo { get; set; }
    public string Nome { get; set; } = string.Empty;

    public ICollection<Cidade> Cidades { get; set; } = new List<Cidade>();
}
