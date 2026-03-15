namespace Api.Domain.Entities;

public class CaseStudy
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Content { get; private set; }
    public string ImageUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    public Guid UserId { get; private set; }
    public ApplicationUser User { get; set; }

    public ICollection<ProjectLink> ProjectLinks { get; set; } = [];
    public ICollection<CaseStudyTag> CaseStudyTags { get; set; } = [];

    public CaseStudy(Guid userId, string title, string description, string content, string? imageUrl)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Content = content;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        ImageUrl = imageUrl ??  string.Empty;
    }

    public void AddTag(Guid tagId)
    {
        CaseStudyTags.Add(new CaseStudyTag(Id, tagId));
    }

    public void AddLink(string label, string url, int order)
    {
        ProjectLinks.Add(new ProjectLink(Id, label, url, order));
    }
}