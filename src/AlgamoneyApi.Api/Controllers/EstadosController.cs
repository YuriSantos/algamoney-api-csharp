using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("estados")]
public class EstadosController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public EstadosController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Estado>>> Listar()
    {
        var estados = await _unitOfWork.Estados.GetAllAsync();
        return Ok(estados);
    }
}
