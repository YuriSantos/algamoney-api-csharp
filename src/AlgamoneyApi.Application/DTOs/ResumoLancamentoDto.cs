using AlgamoneyApi.Domain.Enums;

namespace AlgamoneyApi.Application.DTOs;

public class ResumoLancamentoDto
{
    public long Codigo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public decimal Valor { get; set; }
    public TipoLancamento Tipo { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Pessoa { get; set; } = string.Empty;
}
