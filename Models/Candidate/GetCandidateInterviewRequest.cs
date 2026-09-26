public class GetCandidateInterviewRequest
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? CandidateInterviewId { get; set; }
}