namespace HRManagement.API.Models.Attendance
{
    public class GetAttendanceDashboardRequest
    {
        public int? CompanyId { get; set; }

        // Example: "1,2,3"
        public string? BranchIds { get; set; }

        public DateTime? AttendanceDate { get; set; }
    }
}