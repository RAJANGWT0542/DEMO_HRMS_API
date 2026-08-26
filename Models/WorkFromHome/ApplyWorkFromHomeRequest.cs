public class ApplyWorkFromHomeRequest
{
    public int EmployeeId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public int? CreatedBy { get; set; }
}