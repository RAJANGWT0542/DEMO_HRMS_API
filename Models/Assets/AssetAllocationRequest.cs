namespace HRManagement.API.Models.Request
{
    public class AssetAllocationRequest
    {
        public string Action { get; set; } = string.Empty;

        public int? AllocationId { get; set; }
        public int? AssetId { get; set; }
        public int? EmployeeId { get; set; }

        public DateTime? AllocationDate { get; set; }
        public DateTime? ExpectedReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }

        public string? AllocationStatus { get; set; }
        public string? Remarks { get; set; }
        public int? AllocatedBy { get; set; }
        public int? Qty { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}