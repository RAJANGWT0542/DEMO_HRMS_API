using Microsoft.AspNetCore.Mvc;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Training;
using YourProject.Models;
using HRManagement.API.Models;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignaturesMasterController : ControllerBase
    {
        private readonly ISignaturesMasterRepository _repository;

        public SignaturesMasterController(
            ISignaturesMasterRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("SaveSignature")]
        public async Task<IActionResult> SaveSignature(
            [FromBody] SignaturesMasterModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.SignatureType))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "SignatureType is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.PersonName))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "PersonName is required."
                    });
                }

                var allowedTypes = new[]
                {
                    "Trainer",
                    "HRHead",
                    "AuthorizedSignatory"
                };

                if (!allowedTypes.Contains(
                    model.SignatureType,
                    StringComparer.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Invalid SignatureType."
                    });
                }

                if (model.SignatureBase64 != null &&
                    string.IsNullOrWhiteSpace(model.SignatureBase64))
                {
                    model.SignatureBase64 = null;
                }

                var result = await _repository.SaveSignatureAsync(model);

                if (result.Status == 0)
                {
                    return BadRequest(new
                    {
                        status = result.Status,
                        message = result.Message
                    });
                }

                return Ok(new
                {
                    status = result.Status,
                    message = result.Message,
                    data = new
                    {
                        signatureId = result.Data
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving the signature.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("GetSignatures")]
        public async Task<IActionResult> GetSignatures(
            [FromQuery] GetSignaturesMasterRequest request)
        {
            if (request.SignatureTypes != null)
            {
                var allowedTypes = new HashSet<string>(
                    new[]
                    {
                        "Trainer",
                        "HRHead",
                        "AuthorizedSignatory"
                    },
                    StringComparer.OrdinalIgnoreCase
                );

                if (request.SignatureTypes.Any(
                    type => string.IsNullOrWhiteSpace(type)
                            || !allowedTypes.Contains(type.Trim())))
                {
                    return BadRequest(new
                    {
                        Status = 0,
                        Message = "Invalid SignatureType. Allowed values: Trainer, HRHead, AuthorizedSignatory.",
                        Data = (object?)null
                    });
                }
            }

            var response = await _repository.GetSignaturesAsync(request);

            return Ok(response);
        }
    }
}