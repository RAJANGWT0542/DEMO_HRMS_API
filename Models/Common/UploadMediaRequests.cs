using Microsoft.AspNetCore.Http;

namespace HRManagement.API.Models.Common
{
    public class VideoUploadDto
    {
        public IFormFile File { get; set; } = null!;
        public string? Folder { get; set; } = "hrms/videos";
    }

    public class ImageUploadDto
    {
        public IFormFile File { get; set; } = null!;
        public string? Folder { get; set; } = "hrms/images";
    }

    public class UploadBase64VideoRequest
    {
        public string VideoBase64 { get; set; } = string.Empty;
        public string? Folder { get; set; } = "hrms/videos";
        public string? FileName { get; set; }
    }

    public class UploadBase64ImageRequest
    {
        public string ImageBase64 { get; set; } = string.Empty;
        public string? Folder { get; set; } = "hrms/images";
        public string? FileName { get; set; }
    }

    public class DeleteAttendanceVideoRequest
    {
        public string? PublicId { get; set; }
        public List<string>? PublicIds { get; set; }
    }
}
