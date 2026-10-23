namespace HRManagement.API.Models.Requests
{
    public class EmployeeExpenseRequest
    {
        public int ClaimId { get; set; }

        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string? Department { get; set; }

        public string? ExpenseType { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string? ExpenseCategory { get; set; }
        public string? PaymentMode { get; set; }

        public string Purpose { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ProjectClient { get; set; }

        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public int? ApprovedBy { get; set; }

        public List<EmployeeExpenseAttachmentRequest>? Attachments { get; set; }
    }

    public class EmployeeExpenseAttachmentRequest
    {
        public string FileName { get; set; } = string.Empty;
        public string? ContentType { get; set; }
        public string Base64Data { get; set; } = string.Empty;
    }
}