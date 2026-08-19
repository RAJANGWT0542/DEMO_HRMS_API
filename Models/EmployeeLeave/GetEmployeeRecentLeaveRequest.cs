namespace HRManagement.API.Models.EmployeeLeave
{
    public class GetEmployeeRecentLeaveRequest
    {
        public int EmployeeId { get; set; }

        public int CompanyId { get; set; }

        public int BranchId { get; set; }
    }
}