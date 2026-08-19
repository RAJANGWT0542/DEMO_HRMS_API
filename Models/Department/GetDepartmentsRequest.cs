namespace HRManagement.API.Models.Department
{
    public class GetDepartmentsRequest
    {
        public int CompanyId { get; set; }

        public int? BranchId { get; set; }
    }
}