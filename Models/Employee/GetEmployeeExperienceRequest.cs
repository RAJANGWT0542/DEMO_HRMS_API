public class GetEmployeeExperienceRequest
{
    public int CompanyId { get; set; }
    public string? BranchIds { get; set; }
    public string? DepartmentIds { get; set; }
    public int? EmployeeId { get; set; }
}