public class EmployeeAdvanceStatusModel
{
    public int AdvanceRequestId { get; set; }

    public string Status { get; set; } = string.Empty;

    public int? ModifiedBy { get; set; }

    public string? Remarks { get; set; }
}