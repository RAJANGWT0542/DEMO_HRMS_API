public class AnnouncementRequest
{
    public int? AnnouncementId { get; set; }

    public int CompanyId { get; set; }
    public int? BranchId { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }

    public string? AnnouncementType { get; set; }

    public DateTime? PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }

    public int? CreatedBy { get; set; }
    public int? ModifiedBy { get; set; }
}