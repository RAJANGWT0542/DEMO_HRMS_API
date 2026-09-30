namespace HRManagement.API.Models.Employee
{
    public class GetEmployee360LeaveBalanceDashboardRequest
    {
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public int Year { get; set; }
        public int? EmployeeId { get; set; }
    }
}