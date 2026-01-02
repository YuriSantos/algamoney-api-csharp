using System.ComponentModel.DataAnnotations;
using AlgamoneyApi.Domain.Enums;

namespace AlgamoneyApi.Domain.Entities;

public class Lancamento
{
    public long Codigo { get; set; }

    [Required]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public DateTime DataVencimento { get; set; }

    public DateTime? DataPagamento { get; set; }

    [Required]
    public decimal Valor { get; set; }

    public string? Observacao { get; set; }

    [Required]
    public TipoLancamento Tipo { get; set; }

    public string? Anexo { get; set; }

    public string? UrlAnexo { get; set; }

    [Required]
    public long CategoriaCodigo { get; set; }
    public Categoria Categoria { get; set; } = null!;

    [Required]
    public long PessoaCodigo { get; set; }
    public Pessoa Pessoa { get; set; } = null!;
}
