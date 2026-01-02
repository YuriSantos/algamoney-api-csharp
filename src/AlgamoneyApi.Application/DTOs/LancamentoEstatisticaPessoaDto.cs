using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Enums;

namespace AlgamoneyApi.Application.DTOs;

public class LancamentoEstatisticaPessoaDto
{
    public TipoLancamento Tipo { get; set; }
    public Pessoa Pessoa { get; set; } = null!;
    public decimal Total { get; set; }
}
