public class AddEmployeeOvertimeAllowedRequest
{
    public int EmployeeId { get; set; }

    public DateTime PermissionDate { get; set; }

    public string PermissionType { get; set; } = string.Empty;

    public int? HolidayId { get; set; }

    public string? Reason { get; set; }

    public int CreatedBy { get; set; }
}