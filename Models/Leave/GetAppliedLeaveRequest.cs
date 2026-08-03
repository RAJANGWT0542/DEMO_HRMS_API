namespace HRManagement.API.Models.Leave
{
    public class GetAppliedLeaveRequest
    {
        public int EmployeeId { get; set; }

        public string? Status { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}