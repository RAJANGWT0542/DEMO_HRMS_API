namespace HRManagement.API.Service
{
    public interface IOtpService
    {
        Task<string> GenerateOtp();

        Task<bool> CheckEmployeeForOtp(
            string contactNo);

        Task<string> SendOtp(
            string contactNo,
            string otp);

        Task<bool> SaveOtp(
            string contactNo,
            string otp);

        Task<dynamic> VerifyOtp(
            string contactNo,
            string otp);

        Task<dynamic> GetUserDetailsAfterOtp(
            int userId);

        Task<dynamic> InsertOtpLoginHistory(
            int userId,
            string? ipAddress,
            string? deviceName,
            string? deviceType,
            string? browserName,
            string? operatingSystem);
    }
}