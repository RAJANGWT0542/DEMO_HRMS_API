namespace HRManagement.API.Models.Employee
{
    public class GetEmployeeDashboardMonthlyRequest
    {
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }
}