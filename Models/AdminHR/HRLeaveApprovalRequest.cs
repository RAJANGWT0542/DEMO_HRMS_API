
public class HRLeaveApprovalRequest
{
    public int LeaveApplicationId { get; set; }

    public int HRUserId { get; set; }

    public string HRApproved { get; set; } = string.Empty;

    public string? HRApprovalRemarks { get; set; }
}
