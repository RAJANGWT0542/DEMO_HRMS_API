namespace HRManagement.API.Models
{
    public class EmployeeFilterRequest
    {
        public int? CreatedBy { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DesignationId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}