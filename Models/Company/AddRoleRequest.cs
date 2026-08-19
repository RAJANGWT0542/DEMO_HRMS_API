namespace HRManagement.API.Models.Company
{
    public class AddRoleRequest
    {
        public string RoleName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CreatedBy { get; set; }
    }
}