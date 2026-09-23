namespace HRManagement.API.Models.Employee
{
    public class GetEmployeeStatusSummaryRequest
    {
        public int CompanyId { get; set; }

        public int BranchId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }
    }
}