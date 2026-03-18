using Api.Infrastructure;
using Api.Infrastructure.Ef;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.CaseStudy;

public static class GetCaseStudies
{
    public record GetCaseStudiesResponse(
        Guid Id,
        string Title,
        string Description,
        string? ImageUrl,
        DateTime CreatedAt,
        List<string> Tags
    );

    public sealed class Handler
    {
        private readonly AppDbContext _context;

        public Handler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<GetCaseStudiesResponse>> Handle(Guid userId, CancellationToken cancellationToken)
        {

            return await _context.CaseStudies
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Include(x => x.CaseStudyTags)
                .ThenInclude(x => x.Tag)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new GetCaseStudiesResponse(
                    x.Id,
                    x.Title,
                    x.Description,
                    x.ImageUrl,
                    x.CreatedAt,
                    x.CaseStudyTags.Select(t => t.Tag.Name).ToList()
                ))
                .ToListAsync(cancellationToken);
        }
    }

    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapGet("api/case-studies/user/{userId:guid}", async (
                    Guid userId,
                    Handler handler,
                    CancellationToken cancellationToken) =>
                {
                    var response = await handler.Handle(userId, cancellationToken);
                    return Results.Ok(response);
                })
                .WithTags("CaseStudies");
        }
    }
}