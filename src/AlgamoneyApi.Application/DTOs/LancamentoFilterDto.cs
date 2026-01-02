namespace AlgamoneyApi.Application.DTOs;

public class LancamentoFilterDto
{
    public string? Descricao { get; set; }
    public DateTime? DataVencimentoDe { get; set; }
    public DateTime? DataVencimentoAte { get; set; }
}
