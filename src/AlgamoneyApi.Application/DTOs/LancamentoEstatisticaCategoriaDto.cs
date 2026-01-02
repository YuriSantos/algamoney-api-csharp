using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Application.DTOs;

public class LancamentoEstatisticaCategoriaDto
{
    public Categoria Categoria { get; set; } = null!;
    public decimal Total { get; set; }
}
