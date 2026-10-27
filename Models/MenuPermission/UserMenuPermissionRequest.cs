namespace HRManagement.API.Models
{
    public class UserMenuPermissionRequest
    {
        public int UserId { get; set; }

        // Example: "1,2,3,14,15"
        public string MenuIds { get; set; } = string.Empty;

        public bool IsAllowed { get; set; }
    }
}