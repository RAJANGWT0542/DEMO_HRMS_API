public class GetClientSideEmployeesAllowedRequest
{
    public int? EmployeeId { get; set; }

    public int? HospitalId { get; set; }

    public bool? IsAllowed { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}