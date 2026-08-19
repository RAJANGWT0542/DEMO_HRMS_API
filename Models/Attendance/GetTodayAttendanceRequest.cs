namespace HRManagement.API.Models.Attendance
{
    public class GetTodayAttendanceRequest
    {
        public int EmployeeId { get; set; }

        public int CompanyId { get; set; }

        public int BranchId { get; set; }
    }
}