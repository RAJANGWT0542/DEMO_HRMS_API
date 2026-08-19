namespace HRManagement.API.Models.Company
{
    public class AddDepartmentRequest
    {
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentShortName { get; set; }
        public int? DepartmentHead { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
    }
}