using AlgamoneyApi.Domain.Enums;

namespace AlgamoneyApi.Application.DTOs;

public class LancamentoEstatisticaDiaDto
{
    public TipoLancamento Tipo { get; set; }
    public DateTime Dia { get; set; }
    public decimal Total { get; set; }
}
