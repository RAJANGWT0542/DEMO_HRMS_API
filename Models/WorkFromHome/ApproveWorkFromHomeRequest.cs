public class ApproveWorkFromHomeRequest
{
    public int WorkFromHomeId { get; set; }

    public int ApprovedBy { get; set; }

    // 1 = Approve
    // 2 = Reject
    public int ActionType { get; set; }
}