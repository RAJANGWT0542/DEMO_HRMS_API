using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using HRManagement.API.Interfaces;
using Microsoft.AspNetCore.Http;

namespace HRManagement.API.Service
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task<ImageUploadResult> UploadImageAsync(IFormFile file, string? folder = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty.", nameof(file));

            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            return await _cloudinary.UploadAsync(uploadParams);
        }

        public async Task<ImageUploadResult> UploadBase64ImageAsync(string base64String, string? folder = null, string? fileName = null)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                throw new ArgumentException("Base64 string cannot be empty.", nameof(base64String));

            string fileData = base64String;
            if (!base64String.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                fileData = $"data:image/png;base64,{base64String}";
            }

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName ?? Guid.NewGuid().ToString(), fileData),
                Folder = folder
            };

            return await _cloudinary.UploadAsync(uploadParams);
        }

        public async Task<VideoUploadResult> UploadVideoAsync(IFormFile file, string? folder = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty.", nameof(file));

            await using var stream = file.OpenReadStream();
            var uploadParams = new VideoUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            if (file.Length > 20 * 1024 * 1024)
            {
                return await _cloudinary.UploadLargeAsync(uploadParams);
            }

            return await _cloudinary.UploadAsync(uploadParams);
        }

        public async Task<VideoUploadResult> UploadBase64VideoAsync(string base64String, string? folder = null, string? fileName = null)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                throw new ArgumentException("Base64 string cannot be empty.", nameof(base64String));

            string fileData = base64String;
            if (!base64String.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                fileData = $"data:video/mp4;base64,{base64String}";
            }

            var uploadParams = new VideoUploadParams
            {
                File = new FileDescription(fileName ?? Guid.NewGuid().ToString(), fileData),
                Folder = folder
            };

            return await _cloudinary.UploadAsync(uploadParams);
        }

        public async Task<RawUploadResult> UploadRawFileAsync(IFormFile file, string? folder = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty.", nameof(file));

            await using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            return await _cloudinary.UploadAsync(uploadParams);
        }

        public async Task<DeletionResult> DeleteFileAsync(string publicId, ResourceType resourceType = ResourceType.Image)
        {
            if (string.IsNullOrWhiteSpace(publicId))
                throw new ArgumentException("Public ID cannot be empty.", nameof(publicId));

            var deleteParams = new DeletionParams(publicId)
            {
                ResourceType = resourceType
            };

            return await _cloudinary.DestroyAsync(deleteParams);
        }

        public async Task<DelResResult> DeleteFilesAsync(List<string> publicIds, ResourceType resourceType = ResourceType.Video)
        {
            if (publicIds == null || publicIds.Count == 0)
                throw new ArgumentException("Public IDs cannot be empty.", nameof(publicIds));

            var delParams = new DelResParams
            {
                PublicIds = publicIds,
                ResourceType = resourceType
            };

            return await _cloudinary.DeleteResourcesAsync(delParams);
        }
    }
}
