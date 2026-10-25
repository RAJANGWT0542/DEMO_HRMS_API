namespace HRManagement.API.Models.Request
{
    public class AssetRequest
    {
        public int? AssetId { get; set; }
        public string? AssetName { get; set; }
        public int? CategoryId { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PurchaseCost { get; set; }
        public DateTime? WarrantyExpiryDate { get; set; }
        public string? VendorName { get; set; }
        public int? BranchId { get; set; }
        public string? Location { get; set; }
        public string? AssetStatus { get; set; }
        public string? ConditionStatus { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public int? Qty { get; set; }

        // GET filters
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}