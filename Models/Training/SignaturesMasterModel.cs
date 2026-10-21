namespace YourProject.Models
{
    public class SignaturesMasterModel
    {
        public int SignatureId { get; set; }

        public string SignatureType { get; set; } = string.Empty;

        public string PersonName { get; set; } = string.Empty;

        public string? Designation { get; set; }

        public string? DepartmentName { get; set; }

        public int? EmployeeId { get; set; }

        public int? CompanyId { get; set; }

        public int? BranchId { get; set; }

        public string? OrganizationName { get; set; }

        public string? SignatureBase64 { get; set; }

        public string? SignatureMimeType { get; set; }

        public int? CreatedBy { get; set; }
    }


}