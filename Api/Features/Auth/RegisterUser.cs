using Api.Domain.Entities;
using Api.Infrastructure.Jwt;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Auth;

public static class RegisterUser
{
    public record RegisterUserCommand(
        string DisplayName,
        string Email,
        string Password
    );
    
    public record RegisterUserResponse(
        string Token
    );
    
    public sealed class Handler
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtService _jwtService;

        public Handler(UserManager<ApplicationUser> userManager, JwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<RegisterUserResponse> Handle(RegisterUserCommand command)
        {
            var user = new ApplicationUser(command.DisplayName)
            {
                Email = command.Email,
                UserName = command.Email,
            };
            
            var result = await _userManager.CreateAsync(user,  command.Password);
            
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(errors);
            }
            
            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtService.GenerateToken(user, roles);
            
            return new RegisterUserResponse(token);
        }
    }
    
    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("api/auth/register", async (RegisterUserCommand command, Handler handler, CancellationToken cancellationToken) =>
                {
                    return await handler.Handle(command);
                })
                .WithTags("Auth");
        }
    }
    
}