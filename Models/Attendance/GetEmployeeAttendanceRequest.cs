namespace HRManagement.API.Models.Attendance
{
    public class GetEmployeeAttendanceRequest
    {
        public int EmployeeId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}