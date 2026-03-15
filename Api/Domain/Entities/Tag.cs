namespace Api.Domain.Entities;

public class Tag
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    public ICollection<CaseStudyTag> CaseStudyTags { get; set; } = [];
    
    protected Tag() { }

    public Tag(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
}