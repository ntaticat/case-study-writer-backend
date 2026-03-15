using Microsoft.AspNetCore.Identity;

namespace Api.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public ICollection<CaseStudy> CaseStudies { get; set; } = [];

    public ApplicationUser() { }

    public ApplicationUser(string displayName)
    {
        DisplayName = displayName;
        CreatedAt = DateTime.UtcNow;
    }
}