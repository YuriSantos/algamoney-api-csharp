using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Infrastructure.Security;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;

    public AuthService(IUnitOfWork unitOfWork, IOptions<JwtSettings> jwtSettings)
    {
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<TokenResponseDto?> AuthenticateAsync(LoginDto login)
    {
        var usuario = await _unitOfWork.Usuarios.FindByEmailAsync(login.Email);
        if (usuario == null)
        {
            return null;
        }

        // Verificar senha usando BCrypt
        if (!BCrypt.Net.BCrypt.Verify(login.Senha, usuario.Senha))
        {
            return null;
        }

        var token = GenerateToken(usuario.Email, usuario.Nome, usuario.Permissoes.Select(p => p.Descricao));

        return new TokenResponseDto
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresIn = _jwtSettings.ExpirationMinutes * 60
        };
    }

    private string GenerateToken(string email, string nome, IEnumerable<string> permissoes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Name, nome),
            new(JwtRegisteredClaimNames.Sub, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var permissao in permissoes)
        {
            claims.Add(new Claim(ClaimTypes.Role, permissao));
            claims.Add(new Claim("authorities", permissao));
        }

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
