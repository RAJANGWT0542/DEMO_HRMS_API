namespace HRManagement.API.Models.Attendance
{
    public class GetEmployeeMonthlyAttendanceRequest
    {
        public int EmployeeId { get; set; }

        public int? Month { get; set; }

        public int? Year { get; set; }
    }
}