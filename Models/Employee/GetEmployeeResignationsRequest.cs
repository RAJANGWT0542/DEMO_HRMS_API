namespace HRManagement.API.Models.Employee
{
    public class GetEmployeeResignationsRequest
    {
        public int CompanyId { get; set; }

        public int BranchId { get; set; }

        public int? EmployeeId { get; set; }

        public string? Status { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}