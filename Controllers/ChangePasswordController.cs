using HRManagement.API.Interfaces;
using HRManagement.API.Models.AdminHR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ChangePasswordController : ControllerBase
    {
        private readonly IChangePasswordRepository
            _changePasswordRepository;


        public ChangePasswordController(
            IChangePasswordRepository changePasswordRepository)
        {
            _changePasswordRepository =
                changePasswordRepository;
        }


        // ============================================================
        // SEND OTP
        // ============================================================
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(
            [FromBody] SendChangePasswordOtpRequest request)
        {
            var response =
                await _changePasswordRepository
                    .SendChangePasswordOtpAsync(request);


            if (response.Status == 1)
                return Ok(response);


            return BadRequest(response);
        }


        // ============================================================
        // VERIFY OTP
        // ============================================================
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(
            [FromBody] VerifyChangePasswordOtpRequest request)
        {
            var response =
                await _changePasswordRepository
                    .VerifyChangePasswordOtpAsync(request);


            if (response.Status == 1)
                return Ok(response);


            return BadRequest(response);
        }


        // ============================================================
        // CHANGE PASSWORD
        // ============================================================
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordAfterOtpRequest request)
        {
            var response =
                await _changePasswordRepository
                    .ChangePasswordAfterOtpAsync(request);


            if (response.Status == 1)
                return Ok(response);


            return BadRequest(response);
        }
    }
}