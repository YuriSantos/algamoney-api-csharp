using System.ComponentModel.DataAnnotations;

namespace AlgamoneyApi.Domain.Entities;

public class Categoria
{
    public long Codigo { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;
}
