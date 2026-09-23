public class UpdateShiftRequest
{
    public int ShiftId { get; set; }
    public string ShiftCode { get; set; }
    public string ShiftName { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int GraceTimeInMinutes { get; set; }
    public decimal WorkingHours { get; set; }
    public bool IsNightShift { get; set; }
    public bool IsActive { get; set; }
    public int ModifiedBy { get; set; }
}