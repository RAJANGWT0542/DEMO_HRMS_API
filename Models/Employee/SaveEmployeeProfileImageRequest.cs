namespace HRManagement.API.Models.Employee
{
    public class SaveEmployeeProfileImageRequest
    {
        public int EmployeeId { get; set; }

        public string ProfileImageBase64 { get; set; } = string.Empty;

        public string? ContentType { get; set; }

        public string? FileName { get; set; }

        public int? CreatedBy { get; set; }
    }
}
