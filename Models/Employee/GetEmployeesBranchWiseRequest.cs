namespace HRManagement.API.Models.Employee
{
    public class GetEmployeesBranchWiseRequest
    {
        public int? CompanyId { get; set; }

        // Example: "1,2,3"
        public string? BranchIds { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public bool? IsActive { get; set; }
    }
}