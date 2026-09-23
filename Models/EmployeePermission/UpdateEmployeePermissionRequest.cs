namespace HRManagement.API.Models.EmployeePermission
{
    public class UpdateEmployeePermissionRequest
    {
        public int PermissionId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string HospitalName { get; set; } = string.Empty;

        public string? Reason { get; set; }

        public int ModifiedBy { get; set; }
    }
}