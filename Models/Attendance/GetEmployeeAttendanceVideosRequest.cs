
namespace HRManagement.API.Models.Attendance
{
    public class GetEmployeeAttendanceVideosRequest
    {
        public int? EmployeeId { get; set; }
        public int? AttendanceId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
