using Api.Domain.Entities;
using Api.Infrastructure.Jwt;
using Microsoft.AspNetCore.Identity;

namespace Api.Features.Auth;

public static class LoginUser
{
    public record LoginUserCommand(
        string Email,
        string Password
    );
    
    public record LoginUserResponse(
        string Token
    );
    
    public sealed class Handler
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtService _jwtService;

        public Handler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, JwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        public async Task<LoginUserResponse> Handle(LoginUserCommand command, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(command.Email)
                       ?? throw new InvalidOperationException("Credenciales inválidas.");
            
            var result = await _signInManager.CheckPasswordSignInAsync(user, command.Password, lockoutOnFailure: false);
            
            if (!result.Succeeded)
                throw new InvalidOperationException("Credenciales inválidas.");
            
            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtService.GenerateToken(user, roles);
            
            return new LoginUserResponse(token);
        }
    }
    
    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("api/auth/login", async (LoginUserCommand command, Handler handler, CancellationToken cancellationToken) =>
                {
                    var response = await handler.Handle(command, cancellationToken);
                    return Results.Ok(response);
                })
                .WithTags("Auth");
        }
    }
}