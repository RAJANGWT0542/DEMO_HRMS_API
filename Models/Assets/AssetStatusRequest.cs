namespace HRManagement.API.Models.Request
{
    public class AssetStatusRequest
    {
        public int AssetId { get; set; }
        public bool IsActive { get; set; }
        public int ModifiedBy { get; set; }
    }
}