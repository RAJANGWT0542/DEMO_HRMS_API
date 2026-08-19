namespace HRManagement.API.Models.OTP
{
    public class UpdateOTPSettingsRequest
    {
        public int OTPSettingId { get; set; }

        public int OTPLength { get; set; }
    }
}