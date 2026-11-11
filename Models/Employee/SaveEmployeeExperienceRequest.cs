
public class SaveEmployeeExperienceRequest
{
    public int? ExperienceId { get; set; }
    public int EmployeeId { get; set; }

    public string CompanyName { get; set; } = string.Empty;
    public string? Designation { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public string? TotalExperience { get; set; }
    public decimal? LastSalary { get; set; }

    public string? ReasonForLeaving { get; set; }
    public string? ExperienceCertificate { get; set; }

    public int? CreatedBy { get; set; }
    public int? ModifiedBy { get; set; }
}
