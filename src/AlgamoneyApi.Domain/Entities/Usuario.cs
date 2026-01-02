using System.ComponentModel.DataAnnotations;

namespace AlgamoneyApi.Domain.Entities;

public class Usuario
{
    public long Codigo { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;

    public ICollection<Permissao> Permissoes { get; set; } = new List<Permissao>();
}
