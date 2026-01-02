using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("lancamentos")]
public class LancamentosController : ControllerBase
{
    private readonly ILancamentoService _lancamentoService;

    public LancamentosController(ILancamentoService lancamentoService)
    {
        _lancamentoService = lancamentoService;
    }

    [HttpGet]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<ActionResult<PagedResultDto<Lancamento>>> Pesquisar(
        [FromQuery] LancamentoFilterDto filtro,
        [FromQuery] int page = 0,
        [FromQuery] int size = 20)
    {
        var resultado = await _lancamentoService.FiltrarAsync(filtro, page, size);
        return Ok(resultado);
    }

    [HttpGet("resumo")]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<ActionResult<PagedResultDto<object>>> Resumir(
        [FromQuery] LancamentoFilterDto filtro,
        [FromQuery] int page = 0,
        [FromQuery] int size = 20)
    {
        var resultado = await _lancamentoService.ResumirAsync(filtro, page, size);
        return Ok(resultado);
    }

    [HttpGet("{codigo}")]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<ActionResult<Lancamento>> BuscarPeloCodigo(long codigo)
    {
        var lancamento = await _lancamentoService.GetByIdAsync(codigo);
        if (lancamento == null)
        {
            return NotFound();
        }
        return Ok(lancamento);
    }

    [HttpPost]
    [Authorize(Policy = "CadastrarLancamento")]
    public async Task<ActionResult<Lancamento>> Criar([FromBody] Lancamento lancamento)
    {
        var lancamentoSalvo = await _lancamentoService.SalvarAsync(lancamento);
        return CreatedAtAction(nameof(BuscarPeloCodigo), new { codigo = lancamentoSalvo.Codigo }, lancamentoSalvo);
    }

    [HttpPut("{codigo}")]
    [Authorize(Policy = "CadastrarLancamento")]
    public async Task<ActionResult<Lancamento>> Atualizar(long codigo, [FromBody] Lancamento lancamento)
    {
        var lancamentoAtualizado = await _lancamentoService.AtualizarAsync(codigo, lancamento);
        return Ok(lancamentoAtualizado);
    }

    [HttpDelete("{codigo}")]
    [Authorize(Policy = "RemoverLancamento")]
    public async Task<IActionResult> Remover(long codigo)
    {
        await _lancamentoService.DeletarAsync(codigo);
        return NoContent();
    }

    [HttpGet("estatisticas/por-categoria")]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<ActionResult<IEnumerable<object>>> EstatisticasPorCategoria([FromQuery] DateTime mesReferencia)
    {
        var estatisticas = await _lancamentoService.EstatisticasPorCategoriaAsync(mesReferencia);
        return Ok(estatisticas);
    }

    [HttpGet("estatisticas/por-dia")]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<ActionResult<IEnumerable<object>>> EstatisticasPorDia([FromQuery] DateTime mesReferencia)
    {
        var estatisticas = await _lancamentoService.EstatisticasPorDiaAsync(mesReferencia);
        return Ok(estatisticas);
    }

    [HttpGet("relatorios/por-pessoa")]
    [Authorize(Policy = "PesquisarLancamento")]
    public async Task<IActionResult> RelatorioPorPessoa([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
    {
        try
        {
            var relatorio = await _lancamentoService.RelatorioPorPessoaAsync(inicio, fim);
            return File(relatorio, "application/pdf", "lancamentos-por-pessoa.pdf");
        }
        catch (NotImplementedException)
        {
            return StatusCode(501, "Relatório PDF não implementado");
        }
    }
}
