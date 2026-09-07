namespace HRManagement.API.Models.AdminHR
{
    public class GetEmployeeSalaryStructureRequest
    {
        public int CompanyId { get; set; }
        public string BranchIds { get; set; }
        public int? EmployeeId { get; set; }
    }
}