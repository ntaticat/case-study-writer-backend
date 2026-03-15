namespace Api.Domain.Entities;

public class CaseStudyTag
{
    public Guid CaseStudyId { get; private set; }
    public CaseStudy CaseStudy { get; set; }
    public Guid TagId { get; private set; }
    public Tag Tag { get; set; }
    
    protected CaseStudyTag()
    {}

    public CaseStudyTag(Guid caseStudyId, Guid tagId)
    {
        CaseStudyId = caseStudyId;
        TagId = tagId;
    }
}