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

        public ChangePasswordRepository(
            DapperContext context,
            IOtpService otpService)
        {
            _context = context;
            _otpService = otpService;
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


            return new ApiResponse<dynamic>
            {
                Status =
                    Convert.ToInt32(response.Status),

                Message =
                    Convert.ToString(response.Message),

                Data = null
            };
        }
    }
}