namespace HRManagement.API.Models.Request
{
    public class UpdateEmployeeExpenseStatusRequest
    {
        public int ClaimId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? ApprovedBy { get; set; }
    }
}