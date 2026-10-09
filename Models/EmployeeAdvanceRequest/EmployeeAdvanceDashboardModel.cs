namespace HRManagement.API.Models
{
    public class EmployeeAdvanceDashboardRequest
    {
        public int? FinancialYearStart { get; set; }
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
    }


}