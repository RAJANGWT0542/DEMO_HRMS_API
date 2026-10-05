public class UpdateAttendanceOTApprovalRequest
{
    public int AttendanceId { get; set; }
    public string OTApproved { get; set; } = "Pending";
    public int? ModifiedBy { get; set; }
}