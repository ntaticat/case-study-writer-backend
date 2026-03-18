using Api.Domain.Entities;
using Api.Dtos;
using Api.Infrastructure.Ef;
using Api.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.CaseStudy;

public sealed class UpdateCaseStudy
{
    public record UpdateCaseStudyCommand(
        string? Title,
        string? Description,
        string? Content,
        string? ImageUrl,
        List<string>? Tags,
        List<ProjectLinkDto>? Links);

    public sealed class Handler
    {
        private readonly AppDbContext _context;
        private readonly CurrentUserService _currentUser;

        public Handler(AppDbContext context, CurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task Handle(Guid id, UpdateCaseStudyCommand command, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var exists = await _context.CaseStudies
                .AnyAsync(cs => cs.Id == id && cs.UserId == userId, cancellationToken);

            if (!exists)
                throw new Exception("CaseStudy not found");

            // Update del CaseStudy directo
            await _context.CaseStudies
                .Where(cs => cs.Id == id)
                .ExecuteUpdateAsync(s => s
                        .SetProperty(cs => cs.Title, cs => command.Title ?? cs.Title)
                        .SetProperty(cs => cs.Description, cs => command.Description ?? cs.Description)
                        .SetProperty(cs => cs.Content, cs => command.Content ?? cs.Content)
                        .SetProperty(cs => cs.ImageUrl, cs => command.ImageUrl ?? cs.ImageUrl)
                        .SetProperty(cs => cs.UpdatedAt, _ => DateTime.UtcNow),
                    cancellationToken);

            if (command.Tags is not null)
            {
                await _context.CaseStudyTags
                    .Where(ct => ct.CaseStudyId == id)
                    .ExecuteDeleteAsync(cancellationToken);

                foreach (var name in command.Tags)
                {
                    var normalized = name.Trim().ToLower();
                    var tag = await _context.Tags
                                  .FirstOrDefaultAsync(t => t.Name == normalized, cancellationToken)
                              ?? new Tag(normalized);

                    if (_context.Entry(tag).State == EntityState.Detached)
                        _context.Tags.Add(tag);

                    await _context.SaveChangesAsync(cancellationToken);

                    _context.CaseStudyTags.Add(new CaseStudyTag(id, tag.Id));
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            if (command.Links is not null)
            {
                await _context.ProjectLinks
                    .Where(pl => pl.CaseStudyId == id)
                    .ExecuteDeleteAsync(cancellationToken);

                var newLinks = command.Links
                    .Select(l => new ProjectLink(id, l.Label, l.Url, l.Order));

                _context.ProjectLinks.AddRange(newLinks);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
    
    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPatch("api/case-studies/{id:guid}", async (
                    Guid id,
                    UpdateCaseStudyCommand command,
                    Handler handler,
                    CancellationToken cancellationToken) =>
                {
                    await handler.Handle(id, command, cancellationToken);
                    return Results.NoContent();
                })
                .WithTags("CaseStudies")
                .RequireAuthorization();
        }
    }
}