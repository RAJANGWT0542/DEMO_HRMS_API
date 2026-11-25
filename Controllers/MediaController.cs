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
        private readonly ILogger<MediaController> _logger;

        private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mov", ".avi", ".mkv", ".webm", ".3gp", ".m4v"
        };

        public MediaController(
            ICloudinaryService cloudinaryService,
            ILogger<MediaController> logger)
        {
            _cloudinaryService = cloudinaryService;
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
        /// Delete a video or file from Cloudinary by its public ID.
        /// </summary>
        [HttpDelete("delete-video")]
        public async Task<IActionResult> DeleteVideo([FromQuery] string publicId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(publicId))
                {
                    return BadRequest(new
                    {
                        status = 0,
                        message = "PublicId is required."
                    });
                }

                var result = await _cloudinaryService.DeleteFileAsync(publicId, ResourceType.Video);

                return Ok(new
                {
                    status = result.Result == "ok" ? 1 : 0,
                    message = result.Result == "ok" ? "Video deleted successfully." : result.Result,
                    result = result.Result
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
    }
}
