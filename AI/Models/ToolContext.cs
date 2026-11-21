namespace HRManagement.API.AI.Models
{
    public class ToolContext
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;

        public bool IsSuperAdmin => RoleId == 3 || RoleName.Equals("Super Admin", System.StringComparison.OrdinalIgnoreCase);
        public bool IsAdmin => RoleId == 1 || RoleName.Equals("Admin", System.StringComparison.OrdinalIgnoreCase) || IsSuperAdmin;
        public bool IsEmployee => RoleId == 2 || RoleName.Equals("Employee", System.StringComparison.OrdinalIgnoreCase);

        public int IntEmployeeId
        {
            get
            {
                if (int.TryParse(EmployeeId, out int id))
                    return id;
                return UserId;
            }
        }
    }
}
