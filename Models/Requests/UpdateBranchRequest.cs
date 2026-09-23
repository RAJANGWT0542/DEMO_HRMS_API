namespace HRManagement.API.Models.Request
{
    public class UpdateBranchRequest
    {
        public int BranchId { get; set; }

        public string BranchName { get; set; }

        public string BranchShortName { get; set; }

        public string? BranchType { get; set; }

        public string Email { get; set; }

        public string PhoneNo { get; set; }

        public string? AlternatePhoneNo { get; set; }

        public string? GSTNo { get; set; }

        public string AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string PinCode { get; set; }

        public string? ManagerName { get; set; }

        public bool IsHeadOffice { get; set; }

        public bool IsActive { get; set; }

        public decimal? BranchLatitude { get; set; }

        public decimal? BranchLongitude { get; set; }

        public string? BranchAddress { get; set; }

        public decimal? AttendanceRadiusMeters { get; set; }

        public int ModifiedBy { get; set; }
    }
}