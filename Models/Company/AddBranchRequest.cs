public class AddBranchRequest
{
    public int CompanyId { get; set; }

    public string BranchCode { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;

    public string BranchShortName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNo { get; set; } = string.Empty;

    public string? AlternatePhoneNo { get; set; }

    public string? GSTNo { get; set; }

    public string AddressLine1 { get; set; } = string.Empty;

    public string? AddressLine2 { get; set; }

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string PinCode { get; set; } = string.Empty;

    public string? ManagerName { get; set; }

    public bool IsHeadOffice { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }

    public string? BranchType { get; set; }

    // New fields
    public decimal? BranchLatitude { get; set; }

    public decimal? BranchLongitude { get; set; }

    public string? BranchAddress { get; set; }
}