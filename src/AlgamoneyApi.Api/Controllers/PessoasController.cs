using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("pessoas")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService;
    }

    [HttpGet]
    [Authorize(Policy = "PesquisarPessoa")]
    public async Task<ActionResult<PagedResultDto<Pessoa>>> Pesquisar(
        [FromQuery] string? nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 20)
    {
        var resultado = await _pessoaService.FindByNomeAsync(nome, page, size);
        return Ok(resultado);
    }

    [HttpGet("{codigo}")]
    [Authorize(Policy = "PesquisarPessoa")]
    public async Task<ActionResult<Pessoa>> BuscarPeloCodigo(long codigo)
    {
        var pessoa = await _pessoaService.GetByIdAsync(codigo);
        if (pessoa == null)
        {
            return NotFound();
        }
        return Ok(pessoa);
    }

    [HttpPost]
    [Authorize(Policy = "CadastrarPessoa")]
    public async Task<ActionResult<Pessoa>> Criar([FromBody] Pessoa pessoa)
    {
        var pessoaSalva = await _pessoaService.SalvarAsync(pessoa);
        return CreatedAtAction(nameof(BuscarPeloCodigo), new { codigo = pessoaSalva.Codigo }, pessoaSalva);
    }

    [HttpPut("{codigo}")]
    [Authorize(Policy = "CadastrarPessoa")]
    public async Task<ActionResult<Pessoa>> Atualizar(long codigo, [FromBody] Pessoa pessoa)
    {
        var pessoaAtualizada = await _pessoaService.AtualizarAsync(codigo, pessoa);
        return Ok(pessoaAtualizada);
    }

    [HttpDelete("{codigo}")]
    [Authorize(Policy = "RemoverPessoa")]
    public async Task<IActionResult> Remover(long codigo)
    {
        await _pessoaService.DeletarAsync(codigo);
        return NoContent();
    }

    [HttpPut("{codigo}/ativo")]
    [Authorize(Policy = "CadastrarPessoa")]
    public async Task<IActionResult> AtualizarPropriedadeAtivo(long codigo, [FromBody] bool ativo)
    {
        await _pessoaService.AtualizarPropriedadeAtivoAsync(codigo, ativo);
        return NoContent();
    }
}
