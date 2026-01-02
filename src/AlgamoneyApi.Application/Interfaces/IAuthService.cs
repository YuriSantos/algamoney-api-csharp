using AlgamoneyApi.Application.DTOs;

namespace AlgamoneyApi.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto?> AuthenticateAsync(LoginDto login);
}
