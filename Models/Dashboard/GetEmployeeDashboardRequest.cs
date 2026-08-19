namespace HRManagement.API.Models.Dashboard
{
    public class GetEmployeeDashboardRequest
    {
        public int EmployeeId { get; set; }

        public int CompanyId { get; set; }

        public int BranchId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}