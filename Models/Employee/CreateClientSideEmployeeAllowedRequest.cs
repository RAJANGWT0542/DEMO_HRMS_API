public class CreateClientSideEmployeeAllowedRequest
{
    public int EmployeeId { get; set; }

    public int? HospitalId { get; set; }

    public string? HospitalName { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public bool IsAllowed { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public string? Reason { get; set; }

    public int? CreatedBy { get; set; }
}