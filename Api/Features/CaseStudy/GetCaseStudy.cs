using Api.Infrastructure;
using Api.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.CaseStudy;

public static class GetCaseStudy
{
    public record GetCaseStudyResponse(
        Guid Id,
        string Title,
        string Description,
        string Content,
        string? ImageUrl,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        Guid UserId,
        List<string> Tags,
        List<GetCaseStudyResponse.ProjectLinkDto> Links
    )
    {
        public record ProjectLinkDto(string Label, string Url, int Order);
    };

    public sealed class Handler
    {
        private readonly AppDbContext _context;

        public Handler(AppDbContext context, CurrentUserService currentUser)
        {
            _context = context;
        }

        public async Task<GetCaseStudyResponse> Handle(Guid id, CancellationToken cancellationToken)
        {
            var caseStudy = await _context.CaseStudies
                .AsNoTracking()
                .Include(x => x.CaseStudyTags)
                    .ThenInclude(x => x.Tag)
                .Include(x => x.ProjectLinks)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new InvalidOperationException("Caso de estudio no encontrado.");

            return new GetCaseStudyResponse(
                caseStudy.Id,
                caseStudy.Title,
                caseStudy.Description,
                caseStudy.Content,
                caseStudy.ImageUrl,
                caseStudy.CreatedAt,
                caseStudy.UpdatedAt,
                caseStudy.UserId,
                caseStudy.CaseStudyTags.Select(x => x.Tag.Name).ToList(),
                caseStudy.ProjectLinks
                    .OrderBy(x => x.Order)
                    .Select(x => new GetCaseStudyResponse.ProjectLinkDto(x.Label, x.Url, x.Order))
                    .ToList()
            );
        }
    }

    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapGet("api/case-studies/{id:guid}", async (
                    Guid id,
                    Handler handler,
                    CancellationToken cancellationToken) =>
                {
                    var response = await handler.Handle(id, cancellationToken);
                    return Results.Ok(response);
                })
                .WithTags("CaseStudies");
        }
    }
}