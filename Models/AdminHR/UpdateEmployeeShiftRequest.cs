public class UpdateEmployeeShiftRequest
{
    public string EmployeeIds { get; set; } = string.Empty;
    public int ShiftId { get; set; }
    public int ModifiedBy { get; set; }
}