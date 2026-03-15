namespace Api.Domain.Entities;

public class ProjectLink
{
    public Guid Id { get; private set; }
    public string Label { get; private set; }
    public string Url { get; private set; }
    public int Order { get; private set; }
    
    public Guid CaseStudyId { get; private set; }
    public CaseStudy CaseStudy { get; set; }

    protected ProjectLink()
    { }

    public ProjectLink(Guid caseStudyId, string label, string url, int order)
    {
        Id = Guid.NewGuid();
        CaseStudyId = caseStudyId;
        Label = label;
        Url = url;
        Order = order;
    }
}