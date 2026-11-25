using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;

namespace HRManagement.API.Interfaces
{
    public interface ICloudinaryService
    {
        Task<ImageUploadResult> UploadImageAsync(IFormFile file, string? folder = null);
        Task<ImageUploadResult> UploadBase64ImageAsync(string base64String, string? folder = null, string? fileName = null);
        Task<VideoUploadResult> UploadVideoAsync(IFormFile file, string? folder = null);
        Task<VideoUploadResult> UploadBase64VideoAsync(string base64String, string? folder = null, string? fileName = null);
        Task<RawUploadResult> UploadRawFileAsync(IFormFile file, string? folder = null);
        Task<DeletionResult> DeleteFileAsync(string publicId, ResourceType resourceType = ResourceType.Image);
        Task<DelResResult> DeleteFilesAsync(List<string> publicIds, ResourceType resourceType = ResourceType.Video);
    }
}
