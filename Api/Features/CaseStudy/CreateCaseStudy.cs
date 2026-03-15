using Api.Domain.Entities;
using Api.Infrastructure;
using Api.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.CaseStudy;

public static class CreateCaseStudy
{
    public record CreateCaseStudyCommand(
        string Title,
        string Description,
        string Content,
        string? ImageUrl,
        List<string> Tags,
        List<CreateCaseStudyCommand.ProjectLinkDto> Links
    )
    {
        public record ProjectLinkDto(string Label, string Url, int Order);
    };
    
    public record CreateCaseStudyResponse(Guid Id);

    public sealed class Handler
    {
        private readonly AppDbContext _context;
        private readonly CurrentUserService _currentUser;

        public Handler(AppDbContext context, CurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }
        
        public async Task<CreateCaseStudyResponse> Handle(CreateCaseStudyCommand command, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var tags = new List<Tag>();
            foreach (var name in command.Tags)
            {
                var normalized = name.Trim().ToLower();
                var tag = await _context.Tags
                    .FirstOrDefaultAsync(t => t.Name == normalized, cancellationToken);

                if (tag is null)
                {
                    tag = new Tag(normalized);
                    _context.Tags.Add(tag);
                }

                tags.Add(tag);
            }

            var caseStudy = new Domain.Entities.CaseStudy(
                userId,
                command.Title,
                command.Description,
                command.Content,
                command.ImageUrl
            );

            foreach (var tag in tags)
                caseStudy.AddTag(tag.Id);

            foreach (var link in command.Links)
                caseStudy.AddLink(link.Label, link.Url, link.Order);

            _context.CaseStudies.Add(caseStudy);
            await _context.SaveChangesAsync(cancellationToken);

            return new CreateCaseStudyResponse(caseStudy.Id);
        }
    }
    
    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("api/case-studies", async (
                    CreateCaseStudyCommand command,
                    Handler handler,
                    CancellationToken cancellationToken) =>
                {
                    var response = await handler.Handle(command, cancellationToken);
                    return Results.Created($"/api/case-studies/{response.Id}", response);
                })
                .WithTags("CaseStudies")
                .RequireAuthorization();
        }
    }
}