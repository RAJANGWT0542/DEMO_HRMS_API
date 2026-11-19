using System.Security.Claims;
using HRManagement.API.AI.Models;
using HRManagement.API.AI.Orchestrator;
using HRManagement.API.AI.Providers;
using HRManagement.API.AI.Registry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AiChatController : ControllerBase
    {
        private readonly HrmsAgentOrchestrator _orchestrator;
        private readonly HrmsToolRegistry _toolRegistry;
        private readonly ILlmProviderFactory _providerFactory;

        public AiChatController(
            HrmsAgentOrchestrator orchestrator, 
            HrmsToolRegistry toolRegistry,
            ILlmProviderFactory providerFactory)
        {
            _orchestrator = orchestrator;
            _toolRegistry = toolRegistry;
            _providerFactory = providerFactory;
        }

        [HttpPost("message")]
        public async Task<IActionResult> ProcessMessage([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                return BadRequest(new { status = 0, message = "Message content is required." });
            }

            try
            {
                var context = ExtractToolContext();
                var response = await _orchestrator.ProcessMessageAsync(request, context, cancellationToken);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                { 
                    status = 0, 
                    success = false, 
                    message = ex.Message, 
                    details = ex.InnerException?.Message ?? ex.Message 
                });
            }
        }

        [HttpGet("tools")]
        public IActionResult GetAvailableTools()
        {
            var context = ExtractToolContext();
            var tools = _toolRegistry.GetToolsForContext(context)
                .Select(t => new
                {
                    name = t.Name,
                    description = t.Description,
                    requiresConfirmation = t.RequiresConfirmation
                });

            var currentProvider = _providerFactory.GetProvider();

            return Ok(new
            {
                status = 1,
                provider = currentProvider.ProviderName,
                user = new
                {
                    userId = context.UserId,
                    userName = context.UserName,
                    roleName = context.RoleName
                },
                tools
            });
        }

        private ToolContext ExtractToolContext()
        {
            var claims = HttpContext.User.Claims.ToList();

            int userId = 0;
            var userIdClaim = claims.FirstOrDefault(c => c.Type == "UserId" || c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim != null) int.TryParse(userIdClaim.Value, out userId);

            int roleId = 0;
            var roleIdClaim = claims.FirstOrDefault(c => c.Type == "RoleId");
            if (roleIdClaim != null) int.TryParse(roleIdClaim.Value, out roleId);

            var employeeId = claims.FirstOrDefault(c => c.Type == "EmployeeId")?.Value ?? string.Empty;
            var userName = claims.FirstOrDefault(c => c.Type == "UserName" || c.Type == ClaimTypes.Name)?.Value ?? "User";
            var email = claims.FirstOrDefault(c => c.Type == "Email" || c.Type == ClaimTypes.Email)?.Value ?? string.Empty;
            var roleName = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "Role")?.Value ?? "Employee";

            return new ToolContext
            {
                UserId = userId,
                EmployeeId = employeeId,
                UserName = userName,
                Email = email,
                RoleId = roleId,
                RoleName = roleName,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                UserAgent = Request.Headers["User-Agent"].ToString()
            };
        }
    }
}
