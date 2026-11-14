public class UpdateUsersRoleRequest
{
    public string EmployeeIds { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public int ModifiedBy { get; set; }
}