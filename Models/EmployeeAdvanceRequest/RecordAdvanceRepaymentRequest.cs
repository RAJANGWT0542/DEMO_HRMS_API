namespace HRManagement.API.Models
{
    public class RecordAdvanceRepaymentRequest
    {
        public int RepaymentId { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? Remarks { get; set; }
        public int? ModifiedBy { get; set; }
    }
}