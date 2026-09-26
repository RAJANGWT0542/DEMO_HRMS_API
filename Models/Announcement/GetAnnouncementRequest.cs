public class GetAnnouncementRequest
{
    public int CompanyId { get; set; }
    public int? BranchId { get; set; }
    public int? AnnouncementId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}