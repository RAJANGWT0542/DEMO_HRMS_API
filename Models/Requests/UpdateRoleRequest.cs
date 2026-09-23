namespace HRManagement.API.Models.Request
{
    public class UpdateRoleRequest
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int ModifiedBy { get; set; }
    }
}