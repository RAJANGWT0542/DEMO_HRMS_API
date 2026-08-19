namespace HRManagement.API.Models.Employee
{
    public class AddEmployeeDocumentRequest
    {
        public int EmployeeId { get; set; }

        public string DocumentType { get; set; } = string.Empty;

        public string DocumentNumber { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }

        public string? Remarks { get; set; }

        public bool IsVerified { get; set; } = false;

        public int CreatedBy { get; set; }
    }
}