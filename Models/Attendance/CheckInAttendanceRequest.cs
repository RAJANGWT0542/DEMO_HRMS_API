namespace HRManagement.API.Models.Attendance
{
    public class CheckInAttendanceRequest
    {
        public int EmployeeId { get; set; }

        public DateTime? CheckInTime { get; set; }

        public string? Remarks { get; set; }

        public int CreatedBy { get; set; }

        public decimal CurrentLatitude { get; set; }

        public decimal CurrentLongitude { get; set; }

        public string? DeviceName { get; set; }

        public string? DeviceIP { get; set; }

        public string? Address { get; set; }

        public string? SelfieImage { get; set; }
    }
}