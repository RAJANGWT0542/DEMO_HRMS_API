namespace HRManagement.API.Models.Request
{
    public class GetEmployeeExpenseRequest
    {
        public int? ClaimId { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}