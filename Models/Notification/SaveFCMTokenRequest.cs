namespace HRManagement.API.Models.Notification
{
    public class SaveFCMTokenRequest
    {
        public int EmployeeId { get; set; }

        public string FCMToken { get; set; } = string.Empty;

        public string? DeviceName { get; set; }

        public string? DeviceType { get; set; }
    }
}