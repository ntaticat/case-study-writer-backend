using Api.Infrastructure.Ef;
using Api.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.CaseStudy;

public static class DeleteCaseStudy
{
    public sealed class Handler
    {
        private readonly AppDbContext _context;
        private readonly CurrentUserService _currentUser;

        public Handler(AppDbContext context, CurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task Handle(Guid id, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var caseStudy = await _context.CaseStudies
                .FirstOrDefaultAsync(cs => cs.Id == id && cs.UserId == userId, cancellationToken);

            if (caseStudy is null)
                throw new Exception("CaseStudy not found");

            _context.CaseStudies.Remove(caseStudy);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapDelete("api/case-studies/{id:guid}", async (
                    Guid id,
                    Handler handler,
                    CancellationToken cancellationToken) =>
                {
                    await handler.Handle(id, cancellationToken);
                    return Results.NoContent();
                })
                .WithTags("CaseStudies")
                .RequireAuthorization();
        }
    }
}