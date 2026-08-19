namespace HRManagement.API.Models.Company
{
    public class AddShiftRequest
    {
        public string ShiftCode { get; set; } = string.Empty;
        public string ShiftName { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int GraceTimeInMinutes { get; set; }
        public decimal WorkingHours { get; set; }
        public bool IsNightShift { get; set; }
        public bool IsActive { get; set; } = true;
        public int? CreatedBy { get; set; }
    }
}
