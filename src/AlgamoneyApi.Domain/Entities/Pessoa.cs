using System.ComponentModel.DataAnnotations;

namespace AlgamoneyApi.Domain.Entities;

public class Pessoa
{
    public long Codigo { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public Endereco Endereco { get; set; } = new();

    public ICollection<Contato> Contatos { get; set; } = new List<Contato>();
}
