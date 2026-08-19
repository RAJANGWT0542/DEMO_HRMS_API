namespace HRManagement.API.Models.Company
{
    public class AddDesignationRequest
    {
        public int DepartmentId { get; set; }
        public string DesignationCode { get; set; }
        public string DesignationName { get; set; }
        public string DesignationShortName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
    }
}