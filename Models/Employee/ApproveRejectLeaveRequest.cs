namespace HRManagement.API.Models.Leave
{
    public class ApproveRejectLeaveRequest
    {
        public int LeaveApplicationId { get; set; }

        public string Status { get; set; } = string.Empty; // Approved / Rejected

        public string ApprovalRemarks { get; set; } = string.Empty;

        public int ActionBy { get; set; }   // HR/Admin UserId
    }
}