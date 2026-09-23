namespace HRManagement.API.Models.Request
{
    public class UpdateDepartmentRequest
    {
        public int DepartmentId { get; set; }

        public string DepartmentCode { get; set; }

        public string DepartmentName { get; set; }

        public string DepartmentShortName { get; set; }

        public string? DepartmentHead { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int ModifiedBy { get; set; }
    }
}