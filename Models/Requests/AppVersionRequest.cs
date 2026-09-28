namespace HRManagement.API.Models
{
    public class AppVersionRequest
    {
        public string Platform { get; set; } = string.Empty;

        public int VersionCode { get; set; }

        public string VersionName { get; set; } = string.Empty;

        public string? DownloadUrl { get; set; }

        public string? ReleaseNotes { get; set; }

        public bool IsMandatory { get; set; } = false;

        public bool IsActive { get; set; } = true;
    }
}