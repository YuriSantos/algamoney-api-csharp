using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Interfaces;

namespace AlgamoneyApi.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("token")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponseDto>> Login([FromBody] LoginDto login)
    {
        var token = await _authService.AuthenticateAsync(login);
        if (token == null)
        {
            return Unauthorized(new { message = "Email ou senha inválidos" });
        }
        return Ok(token);
    }
}
