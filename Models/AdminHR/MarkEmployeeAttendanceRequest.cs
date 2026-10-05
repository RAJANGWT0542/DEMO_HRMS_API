public class MarkEmployeeAttendanceRequest
{
    public int EmployeeId { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int CreatedBy { get; set; }

    public DateTime? AttendanceDate { get; set; }
    public DateTime? CheckInTime { get; set; }

    public string AttendanceStatus { get; set; } = "Present";
    public string? Remarks { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public string? DeviceName { get; set; }
    public string? DeviceIP { get; set; }
    public string? Address { get; set; }

    public string WorkMode { get; set; } = "Office";
}