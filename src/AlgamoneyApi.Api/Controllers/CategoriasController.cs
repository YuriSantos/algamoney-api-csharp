using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("categorias")]
public class CategoriasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriasController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [Authorize(Policy = "PesquisarCategoria")]
    public async Task<ActionResult<IEnumerable<Categoria>>> Listar()
    {
        var categorias = await _unitOfWork.Categorias.GetAllAsync();
        return Ok(categorias);
    }

    [HttpGet("{codigo}")]
    [Authorize(Policy = "PesquisarCategoria")]
    public async Task<ActionResult<Categoria>> BuscarPeloCodigo(long codigo)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(codigo);
        if (categoria == null)
        {
            return NotFound();
        }
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Policy = "CadastrarCategoria")]
    public async Task<ActionResult<Categoria>> Criar([FromBody] Categoria categoria)
    {
        await _unitOfWork.Categorias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();
        return CreatedAtAction(nameof(BuscarPeloCodigo), new { codigo = categoria.Codigo }, categoria);
    }
}
