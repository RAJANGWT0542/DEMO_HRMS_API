public class CandidateExperienceRequest
{
    public int? CandidateExperienceId { get; set; }

    public int CandidateInterviewId { get; set; }

    public string? OrganizationName { get; set; }

    public string? Designation { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string? TotalDuration { get; set; }

    public int? CreatedBy { get; set; }

    public int? ModifiedBy { get; set; }
}