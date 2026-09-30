using HRManagement.API.Helpers;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Auth;
using HRManagement.API.Models.SMS;
using HRManagement.API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtTokenGenerator _jwt;
        private readonly IOtpService _otpService;


        public AuthController(IAuthRepository authRepository, JwtTokenGenerator jwt, IOtpService otpService)
        {
            _authRepository = authRepository;
            _jwt = jwt;
            _otpService = otpService;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authRepository.LoginAsync(request);

            if (response.Status == 1 && response.Data is not null)
            {
                dynamic user = response.Data;
                response.Token = _jwt.GenerateToken(
                    Convert.ToInt32(user?.UserId ?? 0),
                    Convert.ToString(user?.EmployeeId) ?? string.Empty,
                    Convert.ToString(user?.UserName) ?? string.Empty,
                    Convert.ToString(user?.Email) ?? string.Empty,
                    Convert.ToInt32(user?.RoleId ?? 0),
                    Convert.ToString(user?.RoleName) ?? string.Empty);
            }

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout(LogoutRequest request)
        {
            var response = await _authRepository.LogoutAsync(request.UserId);

            return Ok(response);
        }



        [AllowAnonymous]
        [HttpPost("SendOtp")]
        public async Task<IActionResult> SendOtp(
        [FromQuery] string contactNo)
        {
            try
            {
                // 1. Validate contact number
                if (string.IsNullOrWhiteSpace(contactNo))
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Contact number is required."
                    });
                }
                // 2. Clean contact number
                var cleanContactNo = new string(contactNo.Where(char.IsDigit).ToArray());
                if (cleanContactNo.Length == 12 &&
                    cleanContactNo.StartsWith("91"))
                {
                    cleanContactNo =
                        cleanContactNo.Substring(2);
                }
                // 3. Validate 10 digit number
                if (cleanContactNo.Length != 10)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Please enter a valid 10 digit mobile number."
                    });
                }
                // 4. CHECK EMPLOYEE BEFORE OTP
                var employeeExists = await _otpService.CheckEmployeeForOtp(cleanContactNo);

                if (!employeeExists)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Employee not found. Please contact admin."
                    });
                }
                // 5. Generate 4 digit OTP

                var otp = await _otpService.GenerateOtp();
                // 6. SEND OTP SMS
                var smsResponse = await _otpService.SendOtp(cleanContactNo, otp);
                // 7. SAVE OTP ONLY AFTER SMS SUCCESS

                var saved = await _otpService.SaveOtp(cleanContactNo, otp);

                if (!saved)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "OTP sent successfully but failed to save OTP."
                    });
                }
                // 8. SUCCESS
                return Ok(new
                {
                    Status = 1,
                    Message = "OTP sent successfully.",
                    otpLength = otp.Length
                    // MobileNumber = cleanContactNo,
                    // OTP = otp,
                    // SMSResponse = smsResponse
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }


        [AllowAnonymous]
        [HttpPost("VerifyOtp")]
        public async Task<IActionResult> VerifyOtp(
        [FromBody] VerifyOtpRequest request)
        {
            try
            {
                // Validate request
                if (request == null)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Request is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.ContactNo))
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Contact number is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.Otp))
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "OTP is required."
                    });
                }


                // ========================================================
                // Clean mobile number
                // ========================================================

                var cleanContactNo =
                    new string(
                        request.ContactNo
                            .Where(char.IsDigit)
                            .ToArray()
                    );

                if (cleanContactNo.Length == 12 &&
                    cleanContactNo.StartsWith("91"))
                {
                    cleanContactNo =
                        cleanContactNo.Substring(2);
                }

                if (cleanContactNo.Length != 10)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Please enter a valid 10 digit mobile number."
                    });
                }
                // Verify OTP
                dynamic otpResult =
                    await _otpService.VerifyOtp(
                        cleanContactNo,
                        request.Otp
                    );


                if (otpResult == null ||
                    Convert.ToInt32(otpResult.Status) != 1)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Invalid or expired OTP."
                    });
                }
                // Get UserId

                int userId =
                    Convert.ToInt32(
                        otpResult.UserId
                    );

                // Insert OTP Login History
                dynamic loginHistory =
                    await _otpService.InsertOtpLoginHistory(
                        userId,
                        request.IPAddress,
                        request.DeviceName,
                        request.DeviceType,
                        request.BrowserName,
                        request.OperatingSystem
                    );


                if (loginHistory == null ||
                    Convert.ToInt32(loginHistory.Status) != 1)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "OTP verified but login history could not be saved."
                    });
                }
                // Get complete User + Employee details
                dynamic user =
                    await _otpService.GetUserDetailsAfterOtp(
                        userId
                    );


                if (user == null ||
                    Convert.ToInt32(user.Status) != 1)
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "User details could not be found."
                    });
                }
                // Generate JWT
                var token =
                    _jwt.GenerateToken(
                        Convert.ToInt32(user.UserId),

                        Convert.ToString(user.EmployeeId)
                            ?? string.Empty,

                        Convert.ToString(user.UserName)
                            ?? string.Empty,

                        Convert.ToString(user.Email)
                            ?? string.Empty,

                        Convert.ToInt32(user.RoleId),

                        Convert.ToString(user.RoleName)
                            ?? string.Empty
                    );


                // ========================================================
                // SUCCESS
                // ========================================================

                return Ok(new
                {
                    Status = 1,
                    Message = "OTP verified successfully.",

                    Token = token,

                    LoginHistoryId =
                        Convert.ToInt32(
                            loginHistory.LoginHistoryId
                        ),

                    Data = user
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }




    }
}