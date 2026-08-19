namespace HRManagement.API.Models.SMS
{
    public class VerifyOtpRequest
    {
        public string ContactNo { get; set; } = string.Empty;

        public string Otp { get; set; } = string.Empty;

        public string? IPAddress { get; set; }

        public string? DeviceName { get; set; }

        public string? DeviceType { get; set; }

        public string? BrowserName { get; set; }

        public string? OperatingSystem { get; set; }
    }
}