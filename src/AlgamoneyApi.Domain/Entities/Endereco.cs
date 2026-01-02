namespace AlgamoneyApi.Domain.Entities;

public class Endereco
{
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cep { get; set; }

    public long? CidadeCodigo { get; set; }
    public Cidade? Cidade { get; set; }
}
