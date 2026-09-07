namespace HRManagement.API.Models.AdminHR
{
    public class GetRecentLeaveApplicationsRequest
    {
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
    }
}