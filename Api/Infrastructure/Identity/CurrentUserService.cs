using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Api.Infrastructure.Identity;

public class CurrentUserService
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
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirstValue("sub")
                        ?? _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            return Guid.TryParse(claim, out var id) 
                ? id 
                : throw new UnauthorizedAccessException("Usuario no autenticado.");
        }
    }
}