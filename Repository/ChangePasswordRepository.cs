using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;
using HRManagement.API.Service;
using HRManagement.API.Models.AdminHR;
using HRManagement.API.Models.Common;

namespace HRManagement.API.Repository
{
    public class ChangePasswordRepository : IChangePasswordRepository
    {
        private readonly DapperContext _context;
        private readonly IOtpService _otpService;
        private readonly IRedisService _redis;

        public ChangePasswordRepository(
            DapperContext context,
            IOtpService otpService,
            IRedisService redis)
        {
            _context = context;
            _otpService = otpService;
            _redis = redis;
        }


        // ============================================================
        // 1. SEND OTP
        // ============================================================
        public async Task<ApiResponse<dynamic>> SendChangePasswordOtpAsync(
    SendChangePasswordOtpRequest request)
        {
            using var connection = _context.CreateConnection();

            var employee =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_GetEmployeeMobileForPasswordOTP",
                    new
                    {
                        UserName = request.UserName
                    },
                    commandType: CommandType.StoredProcedure
                );

            if (employee == null ||
                Convert.ToInt32(employee.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = employee?.Message ??
                              "User not found.",
                    Data = null
                };
            }

            // Get mobile from Employees table
            string mobileNo =
                Convert.ToString(employee.MobileNo);

            if (string.IsNullOrWhiteSpace(mobileNo))
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Mobile number is not registered.",
                    Data = null
                };
            }

            // Generate OTP
            string otp =
                await _otpService.GenerateOtp();

            // Save OTP using existing OTP system
            bool saved =
                await _otpService.SaveOtp(
                    mobileNo,
                    otp
                );

            if (!saved)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Unable to save OTP.",
                    Data = null
                };
            }

            // Send OTP SMS
            await _otpService.SendOtp(
                mobileNo,
                otp
            );

            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message =
                    "OTP sent successfully to registered mobile number.",

                Data = new
                {
                    UserName = request.UserName,
                    MobileNo = mobileNo
                }
            };
        }


        // ============================================================
        // 2. VERIFY OTP
        // ============================================================
        public async Task<ApiResponse<dynamic>> VerifyChangePasswordOtpAsync(
            VerifyChangePasswordOtpRequest request)
        {
            using var connection = _context.CreateConnection();


            // Find mobile number using UserName
            var employee =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_GetEmployeeMobileForPasswordOTP",
                    new
                    {
                        UserName = request.UserName
                    },
                    commandType: CommandType.StoredProcedure
                );


            if (employee == null ||
                Convert.ToInt32(employee.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "User not found.",
                    Data = null
                };
            }


            string mobileNo =
                Convert.ToString(employee.MobileNo);


            if (string.IsNullOrWhiteSpace(mobileNo))
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "Mobile number is not registered.",
                    Data = null
                };
            }


            // Verify OTP using existing service
            var result =
                await _otpService.VerifyOtp(
                    mobileNo,
                    request.Otp
                );


            if (result == null ||
                Convert.ToInt32(result.Status) == 0)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message =
                        result?.Message ??
                        "Invalid or expired OTP.",
                    Data = null
                };
            }

            // Save OTP verification proof in Redis (valid for 10 minutes)
            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var redisKey = $"password_reset_verified:{request.UserName.Trim().ToLower()}";
                await _redis.SetAsync(redisKey, "true", TimeSpan.FromMinutes(10));
            }


            return new ApiResponse<dynamic>
            {
                Status = 1,
                Message =
                    "OTP verified successfully. You can now change your password.",
                Data = new
                {
                    UserName = request.UserName,
                    OtpVerified = true
                }
            };
        }


        // ============================================================
        // 3. CHANGE PASSWORD
        // ============================================================
        public async Task<ApiResponse<dynamic>> ChangePasswordAfterOtpAsync(
            ChangePasswordAfterOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "UserName is required.",
                    Data = null
                };
            }

            // Verify if OTP was verified for this UserName via Redis
            var redisKey = $"password_reset_verified:{request.UserName.Trim().ToLower()}";
            var isVerified = await _redis.GetAsync<string>(redisKey);

            if (string.IsNullOrWhiteSpace(isVerified) || isVerified != "true")
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message = "OTP verification is required before changing password.",
                    Data = null
                };
            }

            using var connection = _context.CreateConnection();


            var parameters = new DynamicParameters();


            parameters.Add(
                "@UserName",
                request.UserName,
                DbType.String
            );


            parameters.Add(
                "@NewPassword",
                request.NewPassword,
                DbType.String
            );


            var response =
                await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.SP_ChangePasswordAfterOtp",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );


            if (response == null)
            {
                return new ApiResponse<dynamic>
                {
                    Status = 0,
                    Message =
                        "No response returned from stored procedure.",
                    Data = null
                };
            }

            int status = Convert.ToInt32(response.Status);

            if (status == 1)
            {
                // Remove verification key so it cannot be reused
                await _redis.RemoveAsync(redisKey);
            }


            return new ApiResponse<dynamic>
            {
                Status = status,

                Message =
                    Convert.ToString(response.Message),

                Data = null
            };
        }
    }
}