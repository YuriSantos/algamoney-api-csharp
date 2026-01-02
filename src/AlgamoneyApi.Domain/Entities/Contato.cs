using System.ComponentModel.DataAnnotations;

namespace AlgamoneyApi.Domain.Entities;

public class Contato
{
    public long Codigo { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Telefone { get; set; }

    public long PessoaCodigo { get; set; }
    public Pessoa Pessoa { get; set; } = null!;
}
