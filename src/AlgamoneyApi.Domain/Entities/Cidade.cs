namespace AlgamoneyApi.Domain.Entities;

public class Cidade
{
    public long Codigo { get; set; }
    public string Nome { get; set; } = string.Empty;

    public long EstadoCodigo { get; set; }
    public Estado Estado { get; set; } = null!;
}
