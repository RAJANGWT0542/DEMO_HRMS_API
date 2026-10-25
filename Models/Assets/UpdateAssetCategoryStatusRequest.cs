namespace HRManagement.API.Models.Request
{
    public class UpdateAssetCategoryStatusRequest
    {
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
        public int? ModifiedBy { get; set; }
    }
}