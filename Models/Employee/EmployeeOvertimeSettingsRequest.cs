public class EmployeeOvertimeSettingsRequest
{
    public int OvertimeSettingId { get; set; } = 0;
    public string DayType { get; set; } = string.Empty;
    public string DayName { get; set; } = string.Empty;

    public decimal NormalWorkingHours { get; set; }
    public decimal OvertimeEligibleAfterHours { get; set; }
    public decimal OvertimeMultiplier { get; set; }

    public int MinimumOTMinutes { get; set; } = 0;
    public bool IsOTAllowed { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }
    public int? ModifiedBy { get; set; }
}