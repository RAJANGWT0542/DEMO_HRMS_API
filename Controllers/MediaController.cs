using CloudinaryDotNet.Actions;
using HRManagement.API.Interfaces;
using HRManagement.API.Models.Common;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly ILogger<MediaController> _logger;

        private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mov", ".avi", ".mkv", ".webm", ".3gp", ".m4v"
        };

        public MediaController(
            ICloudinaryService cloudinaryService,
            IAttendanceRepository attendanceRepository,
            ILogger<MediaController> logger)
        {
            _cloudinaryService = cloudinaryService;
            _attendanceRepository = attendanceRepository;
            _logger = logger;
        }

        /// <summary>
        /// Upload a video file (multipart/form-data) to Cloudinary.
        /// </summary>
        [HttpPost("upload-video")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104857600)] // 100 MB limit
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        public async Task<IActionResult> UploadVideo([FromForm] VideoUploadDto dto)
        {
            try
            {
                if (dto?.File == null || dto.File.Length == 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Please provide a valid video file."
                    });
                }

                var extension = Path.GetExtension(dto.File.FileName);
                if (string.IsNullOrWhiteSpace(extension) || !AllowedVideoExtensions.Contains(extension))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = $"Invalid video format. Allowed formats: {string.Join(", ", AllowedVideoExtensions)}"
                    });
                }

                var folder = string.IsNullOrWhiteSpace(dto.Folder) ? "hrms/videos" : dto.Folder;
                var result = await _cloudinaryService.UploadVideoAsync(dto.File, folder);

                if (result.Error != null)
                {
                    _logger.LogError("Cloudinary video upload error: {Error}", result.Error.Message);
                    return BadRequest(new
                    {
                        status = 0,
                        message = result.Error.Message
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Video uploaded successfully.",
                    data = new
                    {
                        url = result.SecureUrl?.ToString() ?? result.Url?.ToString(),
                        publicId = result.PublicId,
                        format = result.Format,
                        duration = result.Duration,
                        bytes = result.Bytes,
                        width = result.Width,
                        height = result.Height,
                        createdAt = result.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during video upload");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Upload a base64-encoded video to Cloudinary.
        /// </summary>
        [HttpPost("upload-video-base64")]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> UploadVideoBase64([FromBody] UploadBase64VideoRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.VideoBase64))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "VideoBase64 string is required."
                    });
                }

                var folder = string.IsNullOrWhiteSpace(request.Folder) ? "hrms/videos" : request.Folder;
                var result = await _cloudinaryService.UploadBase64VideoAsync(
                    request.VideoBase64,
                    folder,
                    request.FileName
                );

                if (result.Error != null)
                {
                    _logger.LogError("Cloudinary base64 video upload error: {Error}", result.Error.Message);
                    return BadRequest(new
                    {
                        status = 0,
                        message = result.Error.Message
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Video uploaded successfully.",
                    data = new
                    {
                        url = result.SecureUrl?.ToString() ?? result.Url?.ToString(),
                        publicId = result.PublicId,
                        format = result.Format,
                        duration = result.Duration,
                        bytes = result.Bytes,
                        width = result.Width,
                        height = result.Height,
                        createdAt = result.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during base64 video upload");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Upload an image file (multipart/form-data) to Cloudinary.
        /// </summary>
        [HttpPost("upload-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImage([FromForm] ImageUploadDto dto)
        {
            try
            {
                if (dto?.File == null || dto.File.Length == 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "Please provide a valid image file."
                    });
                }

                var folder = string.IsNullOrWhiteSpace(dto.Folder) ? "hrms/images" : dto.Folder;
                var result = await _cloudinaryService.UploadImageAsync(dto.File, folder);

                if (result.Error != null)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = result.Error.Message
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Image uploaded successfully.",
                    data = new
                    {
                        url = result.SecureUrl?.ToString() ?? result.Url?.ToString(),
                        publicId = result.PublicId,
                        format = result.Format,
                        bytes = result.Bytes,
                        width = result.Width,
                        height = result.Height
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Upload a base64-encoded image to Cloudinary.
        /// </summary>
        [HttpPost("upload-image-base64")]
        public async Task<IActionResult> UploadImageBase64([FromBody] UploadBase64ImageRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.ImageBase64))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "ImageBase64 string is required."
                    });
                }

                var folder = string.IsNullOrWhiteSpace(request.Folder) ? "hrms/images" : request.Folder;
                var result = await _cloudinaryService.UploadBase64ImageAsync(
                    request.ImageBase64,
                    folder,
                    request.FileName
                );

                if (result.Error != null)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = result.Error.Message
                    });
                }

                return Ok(new
                {
                    status = 1,
                    message = "Image uploaded successfully.",
                    data = new
                    {
                        url = result.SecureUrl?.ToString() ?? result.Url?.ToString(),
                        publicId = result.PublicId,
                        format = result.Format,
                        bytes = result.Bytes,
                        width = result.Width,
                        height = result.Height
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Delete attendance video(s) from both Cloudinary and Database.
        /// Accepts single or multiple publicIds via JSON body or query parameter.
        /// </summary>
        [HttpPost("delete-video")]
        public async Task<IActionResult> DeleteVideo(
            [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] DeleteAttendanceVideoRequest? request,
            [FromQuery] string? publicId = null)
        {
            try
            {
                var idList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Collect from request.PublicIds list
                if (request?.PublicIds != null && request.PublicIds.Count > 0)
                {
                    foreach (var id in request.PublicIds)
                    {
                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            foreach (var part in id.Split(',', StringSplitOptions.RemoveEmptyEntries))
                            {
                                var trimmed = part.Trim();
                                if (!string.IsNullOrEmpty(trimmed))
                                    idList.Add(trimmed);
                            }
                        }
                    }
                }

                // Collect from request.PublicId (single or comma-separated)
                if (!string.IsNullOrWhiteSpace(request?.PublicId))
                {
                    foreach (var part in request.PublicId.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var trimmed = part.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                            idList.Add(trimmed);
                    }
                }

                // Fallback: collect from query string publicId
                if (!string.IsNullOrWhiteSpace(publicId))
                {
                    foreach (var part in publicId.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var trimmed = part.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                            idList.Add(trimmed);
                    }
                }

                if (idList.Count == 0)
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "At least one PublicId is required."
                    });
                }

                var publicIdsList = idList.ToList();
                var commaSeparatedIds = string.Join(",", publicIdsList);

                // 1. Delete from Cloudinary (Cloud)
                DelResResult? cloudResult = null;
                try
                {
                    cloudResult = await _cloudinaryService.DeleteFilesAsync(publicIdsList, ResourceType.Video);
                }
                catch (Exception cloudEx)
                {
                    _logger.LogWarning(cloudEx, "Warning: Failed to delete some/all videos from Cloudinary for PublicIds: {PublicIds}", commaSeparatedIds);
                }

                // 2. Delete from Database using SP_DeleteAttendanceVideoByPublicId
                var dbResponse = await _attendanceRepository.DeleteAttendanceVideoByPublicIdAsync(commaSeparatedIds);

                return Ok(new
                {
                    status = dbResponse.Status,
                    message = dbResponse.Message,
                    data = new
                    {
                        requestedIds = publicIdsList,
                        database = new
                        {
                            status = dbResponse.Status,
                            message = dbResponse.Message,
                            deletedCount = dbResponse.Data?.DeletedCount ?? 0
                        },
                        cloud = new
                        {
                            deleted = cloudResult?.Deleted
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting attendance video(s)");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = 0,
                    message = ex.Message
                });
            }
        }
    }
}
