namespace HRManagement.API.Models.Employee
{
    public class GenerateMonthlyPayrollRequest
    {
        public int CompanyId { get; set; }

        public int BranchId { get; set; }

        public int SalaryMonth { get; set; }

        public int SalaryYear { get; set; }

        public int? EmployeeId { get; set; }

        public int? CreatedBy { get; set; }
    }
}