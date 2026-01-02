using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("cidades")]
public class CidadesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CidadesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Cidade>>> Pesquisar([FromQuery] long estado)
    {
        var cidades = await _unitOfWork.Cidades.FindByEstadoAsync(estado);
        return Ok(cidades);
    }
}
