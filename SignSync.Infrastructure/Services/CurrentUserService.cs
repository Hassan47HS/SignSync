using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SignSync.Application.Interfaces;

namespace SignSync.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var userId = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value
                ??
                _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            return Guid.TryParse(userId, out var id)
                ? id
                : Guid.Empty;
        }
    }
    public Guid CompanyId
    {
        get
        {
            var companyId =
                _httpContextAccessor.HttpContext?.User?
                .FindFirst("CompanyId")?.Value;

            return Guid.TryParse(companyId, out var id)
                ? id
                : Guid.Empty;
        }
    }

    public string Email =>
        _httpContextAccessor.HttpContext?.User?
        .FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

    public string Role =>
        _httpContextAccessor.HttpContext?.User?
        .FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
}