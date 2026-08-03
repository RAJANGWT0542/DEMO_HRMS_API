using HRManagement.API.Helpers;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Auth;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtTokenGenerator _jwt;

        public AuthController(
            IAuthRepository authRepository,
            JwtTokenGenerator jwt)
        {
            _authRepository = authRepository;
            _jwt = jwt;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authRepository.LoginAsync(request);

            if (response.Status == 1)
            {
                dynamic user = response.Data;

                response.Token = _jwt.GenerateToken(
                    Convert.ToInt32(user.UserId),
                    Convert.ToString(user.EmployeeId) ?? string.Empty,
                    Convert.ToString(user.UserName) ?? string.Empty,
                    Convert.ToString(user.Email) ?? string.Empty,
                    Convert.ToInt32(user.RoleId),
                    Convert.ToString(user.RoleName) ?? string.Empty);
            }

            return Ok(response);
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout(LogoutRequest request)
        {
            var response = await _authRepository.LogoutAsync(request.UserId);

            return Ok(response);
        }
    }
}