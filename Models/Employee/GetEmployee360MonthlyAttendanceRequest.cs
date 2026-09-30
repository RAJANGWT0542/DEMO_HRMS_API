namespace HRManagement.API.Models.Employee
{
    public class GetEmployee360MonthlyAttendanceRequest
    {
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
}