public class SaveLeaveTypeRequest
{
    public int? LeaveTypeId { get; set; }
    public string LeaveCode { get; set; } = string.Empty;
    public string LeaveName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPaid { get; set; }
    public decimal MaxDaysPerYear { get; set; }
    public bool CanCarryForward { get; set; }
    public decimal MaxCarryForwardDays { get; set; } = 0;
    public string GenderApplicable { get; set; } = "All";
    public bool IsActive { get; set; } = true;
    public int? CreatedBy { get; set; }
    public int? ModifiedBy { get; set; }
}