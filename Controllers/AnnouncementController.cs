using HRManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementRepository _repository;

        public AnnouncementController(IAnnouncementRepository repository)
        {
            _repository = repository;
        }

        // =========================================================
        // CREATE / UPDATE
        // =========================================================

        [HttpPost("save")]
        public async Task<IActionResult> SaveAnnouncement([FromBody] AnnouncementRequest request)
        {
            try
            {
                if (request.CompanyId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CompanyId is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Title is required."
                    });
                }

                if (request.PublishDate.HasValue &&
                    request.ExpiryDate.HasValue &&
                    request.PublishDate.Value.Date > request.ExpiryDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "PublishDate cannot be greater than ExpiryDate."
                    });
                }

                var result = await _repository.SaveAnnouncementAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while saving announcement.",
                    details = ex.Message
                });
            }
        }

        // =========================================================
        // GET
        // =========================================================

        [HttpGet("get")]
        public async Task<IActionResult> GetAnnouncement(
            [FromQuery] int companyId,
            [FromQuery] int? branchId = null,
            [FromQuery] int? announcementId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                if (companyId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "CompanyId is required."
                    });
                }

                if (fromDate.HasValue &&
                    toDate.HasValue &&
                    fromDate.Value.Date > toDate.Value.Date)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "FromDate cannot be greater than ToDate."
                    });
                }

                var request = new GetAnnouncementRequest
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    AnnouncementId = announcementId,
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var result = await _repository.GetAnnouncementAsync(request);

                return Ok(new
                {
                    status = 1,
                    message = "Announcement details fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while fetching announcements.",
                    details = ex.Message
                });
            }
        }

        // =========================================================
        // DELETE
        // =========================================================

        [HttpPost("delete/{announcementId}")]
        public async Task<IActionResult> DeleteAnnouncement(
            int announcementId,
            [FromQuery] int? modifiedBy = null)
        {
            try
            {
                if (announcementId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "AnnouncementId is required."
                    });
                }

                var result = await _repository.DeleteAnnouncementAsync(
                    announcementId,
                    modifiedBy);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 0,
                    message = "An error occurred while deleting announcement.",
                    details = ex.Message
                });
            }
        }
    }
}